"""Last Lantern roguelite ekonomi simülasyonu.

Hızlı bir tasarım modeli: oyun kodunu çalıştırmaz, GDD §8–15 ve spec 1.3 sayılarıyla
yeni ve becerikli oyuncu botlarını oynatır. Oyun içindeki C# BalanceSimulation ile
sonuçlar karşılaştırılır.

Kullanım:  python tools/sim/roguelite_sim.py [yeni] [becerikli] [--seeds 200] [--table]
"""
import math, random, statistics, json, sys
if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

P = dict(
    # kahraman
    max_hp=120, sword_base=6, sword_step=4, crit_mult=2.0,
    dodge_time=0.4, dodge_cd=1.5, potion_heal=0.30, potion_cap=3,
    # tur ölçeklemesi
    hp_scale=0.07, dmg_scale=0.05, gold_scale=0.05,
    easy_turns=8, easy_rate=0.5,  # ilk 8 turda ölçekleme yarı hızda
    # savaş odaları: (son tur, min, max, aralık, {düşman: ağırlık})
    brackets=[(8, 2, 3, 2.5, {"leech": 4, "wolf": 1}),
              (14, 3, 4, 2.2, {"leech": 4, "wolf": 2, "golem": 1}),
              (21, 4, 5, 1.5, {"leech": 2, "wolf": 2, "golem": 1}),
              (28, 5, 6, 1.2, {"leech": 2, "wolf": 3, "golem": 2})],
    thief_from=5, thief_chance=0.20, thief_steal=0.20,
    gold={"leech": 3, "wolf": 6, "golem": 12, "thief": 18},
    # maden
    mine_time=6.0, vein_min=3, vein_max=5, vein_hp=12, pick_base=3,
    # sandık
    chest_zone=0.55, chest_perfect=0.12, chest_gold=(10, 3), chest_ore=(2, 7),
    chest_weights={"gold": 50, "ore": 30, "potion": 20}, chest_fail_share=0.25,
    # teklif
    offer_weights={"combat": 50, "mine": 25, "chest": 25},
    # boss
    boss_hp=4000, boss_hit=20, boss_hit_every=1.2, boss_wave=45,
    boss_wave_every=(6.0, 4.0), boss_enrage=1.5, boss_gold=150, boss_ore=10,
    # ekipman
    sword_cost=(30, 1.45, 3, 1.35), armor_cost=(30, 1.45, 3, 1.35),
    armor_step=0.05, armor_max=10, sword_max=15,
    transition=2.5,
)
ENEMY = {  # GDD §10 + mevcut asset'ler
    "leech": dict(hp=20, dmg=3, aps=1.0, hits=1, tele=0, delay=0.5, speed=1.6, rng=1.5),
    "wolf":  dict(hp=45, dmg=6, aps=1.2, hits=2, tele=0, delay=0.4, speed=3.2, rng=1.5),
    "golem": dict(hp=120, dmg=12, aps=0.5, hits=1, tele=0.8, delay=0.6, speed=1.0, rng=1.7),
    "thief": dict(hp=60, dmg=4, aps=1.0, hits=1, tele=0, delay=0.4, speed=2.4, rng=1.5),
}
SPAWN_DIST = 7.0
# Beceri ağacı: ad -> (maliyetler, gereksinim)
TREE = {
    "keskin":  ([30, 60, 100, 160, 250], None),           # tık hasarı +%10
    "kritik":  ([60, 120, 200, 320], ("keskin", 1)),      # kritik şansı +%5
    "ruh":     ([150, 300, 500], ("keskin", 2)),          # oto-atak 1/sn, %40/%60/%80
    "beden":   ([30, 60, 100, 160, 250], None),           # maks HP +15
    "nefes":   ([80, 160, 300], ("beden", 1)),            # tur sonu +2 HP
    "cevik":   ([60, 150], ("beden", 1)),                 # kaçınma bekleme -0,3 sn
    "altin":   ([40, 80, 140, 220, 340], None),           # gold +%10
    "kazma":   ([50, 120, 250], ("altin", 1)),            # kazma gücü +1
    "sandik":  ([60, 150], ("altin", 1)),                 # sandık bölgesi +%20
    "erzak":   ([100, 250], ("beden", 2)),                # sefere +1 iksirle başla
}
PLAYERS = {
    "yeni":    dict(tap=3.0, acc=0.85, dodge=0.5, chase=0.5, chest=1.0, vein_acc=0.85, low_hp=0.4),
    "becerikli": dict(tap=5.0, acc=0.95, dodge=0.9, chase=0.9, chest=1.4, vein_acc=0.95, low_hp=0.5),
}

def level(turn, p):
    """Ölçekleme için tur seviyesi: ilk easy_turns tur easy_rate hızında ilerler."""
    easy = min(turn, p["easy_turns"]) - 1
    return easy * p["easy_rate"] + max(0, turn - p["easy_turns"])

class Meta:
    def __init__(s):
        s.gold = 0; s.ore = 0; s.sword = 0; s.armor = 0
        s.tree = {k: 0 for k in TREE}

def stats(m, p):
    t = m.tree
    return dict(
        tap=(p["sword_base"] + p["sword_step"] * m.sword) * (1 + 0.10 * t["keskin"]),
        crit=0.05 * t["kritik"],
        auto=[0, 0.4, 0.6, 0.8][t["ruh"]],
        max_hp=p["max_hp"] + 15 * t["beden"],
        regen=2 * t["nefes"],
        dodge_cd=p["dodge_cd"] - 0.3 * t["cevik"],
        gold_mult=1 + 0.10 * t["altin"],
        pick=p["pick_base"] + t["kazma"],
        chest_zone=1 + 0.20 * t["sandik"],
        potions=t["erzak"],
        armor=min(p["armor_max"], m.armor) * p["armor_step"],
    )

def offer(rng, p):
    types = ["combat"]
    for _ in range(2):
        w = dict(p["offer_weights"])
        if "mine" in types: w.pop("mine")
        k = rng.choices(list(w), weights=list(w.values()))[0]
        types.append(k)
    rng.shuffle(types)
    return types

def plan_combat(rng, turn, p):
    for last, lo, hi, interval, pool in p["brackets"]:
        if turn <= last: break
    n = rng.randint(lo, hi)
    kinds = rng.choices(list(pool), weights=list(pool.values()), k=n)
    if turn >= p["thief_from"] and rng.random() < p["thief_chance"]:
        kinds[rng.randrange(n)] = "thief"
    return kinds, interval

class Run:
    def __init__(s, meta, p, pl, rng):
        s.m, s.p, s.pl, s.rng = meta, p, pl, rng
        s.st = stats(meta, p)
        s.hp = s.st["max_hp"]; s.potions = s.st["potions"]
        s.gold = 0; s.ore = 0; s.time = 0.0; s.dead = False

    def hurt(s, amount, turn, telegraphed=False):
        if telegraphed and s.rng.random() < s.pl["dodge"]: return
        s.hp -= amount * (1 + s.p["dmg_scale"] * level(turn, s.p)) * (1 - s.st["armor"])
        if s.hp < s.st["max_hp"] * 0.3 and s.potions > 0:
            s.potions -= 1; s.hp = min(s.st["max_hp"], s.hp + s.st["max_hp"] * s.p["potion_heal"])
        if s.hp <= 0: s.dead = True

    def hit_roll(s):
        d = s.st["tap"]
        return d * (s.p["crit_mult"] if s.rng.random() < s.st["crit"] else 1)

    def combat(s, turn, kinds, interval, boss=False):
        p, dt = s.p, 0.05
        mult = 1 + p["hp_scale"] * level(turn, p)
        foes = []
        for i, k in enumerate(kinds):
            e = dict(ENEMY[k]); e.update(kind=k, hp=e["hp"] * mult, spawn=i * interval,
                     dist=SPAWN_DIST, cd=e["delay"], alive=True, stolen=0, flee=None)
            foes.append(e)
        t = 0.0; tap_cd = 0.0; auto_cd = 1.0; chase = None
        while True:
            live = [e for e in foes if e["alive"] and e["spawn"] <= t]
            pending = [e for e in foes if e["alive"] and e["spawn"] > t]
            if not live and not pending: break
            if t > 120: break
            for e in live:
                if e["flee"] is not None:
                    e["flee"] -= dt; e["dist"] += 1.2 * dt
                    if e["flee"] <= 0:
                        e["alive"] = False  # kaçtı, gold gitti
                    continue
                if e["dist"] > e["rng"]:
                    e["dist"] = max(e["rng"], e["dist"] - e["speed"] * dt); continue
                e["cd"] -= dt
                if e["cd"] <= 0:
                    e["cd"] += 1 / e["aps"]
                    if e["kind"] == "thief":
                        steal = math.floor(s.gold * p["thief_steal"])
                        s.gold -= steal; e["stolen"] = steal; e["flee"] = 5.0
                        s.hurt(e["dmg"], turn)
                        chase = e if s.rng.random() < s.pl["chase"] else None
                    else:
                        s.hurt(e["dmg"], turn, telegraphed=e["tele"] > 0)
                if s.dead: return
            tap_cd -= dt; auto_cd -= dt
            targets = [e for e in live if e["alive"]]
            if targets:
                tgt = chase if (chase is not None and chase["alive"]) else min(targets, key=lambda e: e["dist"])
                while tap_cd <= 0:
                    tap_cd += 1 / s.pl["tap"]
                    if s.rng.random() < s.pl["acc"]: tgt["hp"] -= s.hit_roll()
                if s.st["auto"] > 0 and auto_cd <= 0:
                    auto_cd += 1.0
                    near = min(targets, key=lambda e: e["dist"])
                    near["hp"] -= s.st["tap"] * s.st["auto"]
                for e in targets:
                    if e["hp"] <= 0 and e["alive"]:
                        e["alive"] = False
                        s.gold += round(p["gold"][e["kind"]] * (1 + p["gold_scale"] * (turn - 1)) * s.st["gold_mult"])
                        s.gold += e["stolen"]
            else:
                tap_cd = max(tap_cd, 0)
            t += dt
        s.time += t

    def boss(s):
        p, dt = s.p, 0.05
        hp = p["boss_hp"]; t = 0; hit_cd = p["boss_hit_every"]; wave_cd = p["boss_wave_every"][0]
        tap_cd = 0; auto_cd = 1; summoned = False
        while hp > 0:
            frac = hp / p["boss_hp"]
            phase = 1 if frac > 0.6 else (2 if frac > 0.25 else 3)
            if phase >= 2 and not summoned:
                summoned = True
                # iki sülük: basitçe ek tık süresi + hasar olarak, ayrı mini savaş
                s.combat(30, ["leech", "leech"], 0.5)
                if s.dead: return False
            speed = p["boss_enrage"] if phase == 3 else 1.0
            hit_cd -= dt * speed; wave_cd -= dt
            if hit_cd <= 0:
                hit_cd += p["boss_hit_every"]; s.hp -= p["boss_hit"] * (1 - s.st["armor"])
            if wave_cd <= 0:
                wave_cd += p["boss_wave_every"][0 if phase == 1 else 1]
                if s.rng.random() >= s.pl["dodge"]: s.hp -= p["boss_wave"] * (1 - s.st["armor"])
            if s.hp < s.st["max_hp"] * 0.3 and s.potions > 0:
                s.potions -= 1; s.hp = min(s.st["max_hp"], s.hp + s.st["max_hp"] * p["potion_heal"])
            if s.hp <= 0: s.dead = True; s.time += t; return False
            tap_cd -= dt; auto_cd -= dt
            while tap_cd <= 0:
                tap_cd += 1 / s.pl["tap"]
                if s.rng.random() < s.pl["acc"]: hp -= s.hit_roll()
            if s.st["auto"] > 0 and auto_cd <= 0:
                auto_cd += 1.0; hp -= s.st["tap"] * s.st["auto"]
            t += dt
            if t > 300: s.dead = True; s.time += t; return False
        s.time += t
        s.gold += round(p["boss_gold"] * s.st["gold_mult"]); s.ore += p["boss_ore"]
        return True

    def mine(s, turn):
        p = s.p
        veins = s.rng.randint(p["vein_min"], p["vein_max"])
        taps = int(p["mine_time"] * s.pl["tap"])
        need = math.ceil(p["vein_hp"] / s.st["pick"])
        good = sum(1 for _ in range(taps) if s.rng.random() < s.pl["vein_acc"])
        broken = min(veins, good // need)
        s.ore += broken * (1 + turn // 10)
        s.time += p["mine_time"]

    def chest(s, turn):
        p = s.p; s.time += 4.0
        zone = min(0.95, p["chest_zone"] * s.pl["chest"] * s.st["chest_zone"])
        share = 1.0
        if s.rng.random() >= zone:
            share = p["chest_fail_share"]; double = False
        else:
            double = s.rng.random() < p["chest_perfect"] * s.pl["chest"]
        k = s.rng.choices(list(p["chest_weights"]), weights=list(p["chest_weights"].values()))[0]
        n = (2 if double else 1) * share
        if k == "gold": s.gold += round((p["chest_gold"][0] + p["chest_gold"][1] * turn) * s.st["gold_mult"] * n)
        elif k == "ore": s.ore += math.floor((p["chest_ore"][0] + turn // p["chest_ore"][1]) * n)
        elif n >= 1: s.potions = min(p["potion_cap"], s.potions + int(n))

    def play(s):
        for turn in range(1, 29):
            opts = offer(s.rng, s.p)
            low = s.hp < s.st["max_hp"] * s.pl["low_hp"]
            safe = [o for o in opts if o != "combat"]
            if low and safe:
                choice = "chest" if "chest" in safe else "mine"
            else:
                w = [s.p["offer_weights"][o] for o in opts]
                choice = s.rng.choices(opts, weights=w)[0]
            if choice == "combat":
                kinds, iv = plan_combat(s.rng, turn, s.p); s.combat(turn, kinds, iv)
            elif choice == "mine": s.mine(turn)
            else: s.chest(turn)
            s.time += s.p["transition"]
            if s.dead: return turn, False
            s.hp = min(s.st["max_hp"], s.hp + s.st["regen"])
        s.hp = s.st["max_hp"]  # 29: kamp
        s.time += 5
        won = s.boss()
        return 30, won

def costs(meta, p):
    """Alınabilir yükseltmeler: (ad, gold, ore)."""
    out = []
    for k, (cs, req) in TREE.items():
        lv = meta.tree[k]
        if lv < len(cs) and (req is None or meta.tree[req[0]] >= req[1]):
            out.append((k, cs[lv], 0))
    g, gm, o, om = p["sword_cost"]
    if meta.sword < p["sword_max"]:
        out.append(("sword", round(g * gm ** meta.sword), round(o * om ** meta.sword)))
    g, gm, o, om = p["armor_cost"]
    if meta.armor < p["armor_max"]:
        out.append(("armor", round(g * gm ** meta.armor), round(o * om ** meta.armor)))
    return out

def shop(meta, p):
    """Yeni oyuncu: parası yeten en ucuz yükseltmeyi alır, bitene kadar tekrarlar."""
    while True:
        ok = [c for c in costs(meta, p) if c[1] <= meta.gold and c[2] <= meta.ore]
        if not ok: return
        k, g, o = min(ok, key=lambda c: (c[1], c[0]))
        meta.gold -= g; meta.ore -= o
        if k == "sword": meta.sword += 1
        elif k == "armor": meta.armor += 1
        else: meta.tree[k] += 1

def career(seed, p, pl, max_runs=40):
    rng = random.Random(seed)
    meta = Meta(); log = []
    for r in range(1, max_runs + 1):
        run = Run(meta, p, pl, rng)
        turn, won = run.play()
        meta.gold += run.gold; meta.ore += run.ore
        log.append(dict(run=r, turn=turn, won=won, time=run.time, gold=run.gold, ore=run.ore))
        shop(meta, p)
        if won: break
    return log, meta

def report(p=P, profile="yeni", seeds=200):
    pl = PLAYERS[profile]
    first_turn, reach, win, t_first, t_full, g1, o1 = [], [], [], [], [], [], []
    for sd in range(1, seeds + 1):
        log, meta = career(sd, p, pl)
        first_turn.append(log[0]["turn"]); t_first.append(log[0]["time"])
        g1.append(log[0]["gold"]); o1.append(log[0]["ore"])
        rr = next((x["run"] for x in log if x["turn"] == 30), None)
        ww = next((x["run"] for x in log if x["won"]), None)
        reach.append(rr); win.append(ww)
        t_full += [x["time"] for x in log if x["turn"] == 30]
    def dist(xs):
        ys = sorted(x for x in xs if x is not None); miss = sum(x is None for x in xs)
        if not ys: return f"hiç (40 seferde {miss}/{len(xs)})"
        q = lambda f: ys[min(len(ys) - 1, int(f * len(ys)))]
        return f"ort {statistics.mean(ys):.1f}, medyan {q(0.5)}, %10–%90: {q(0.1)}–{q(0.9)}" + (f", ulaşamayan {miss}" if miss else "")
    print(f"[{profile}] {seeds} seed")
    print("  İlk sefer ölüm turu :", dist(first_turn))
    print("  İlk sefer süresi sn :", f"ort {statistics.mean(t_first):.0f}")
    print("  İlk sefer gold/ore  :", f"{statistics.mean(g1):.0f} / {statistics.mean(o1):.1f}")
    print("  Boss'a ulaşma seferi:", dist(reach))
    print("  Boss'u yenme seferi :", dist(win))
    if t_full: print("  Tam sefer süresi sn :", f"ort {statistics.mean(t_full):.0f}")
    return first_turn, reach, win

def table(p=P, seeds=200, runs=12):
    """Yeni oyuncu, sefer sefer ortalamalar."""
    rows = {}
    for sd in range(1, seeds + 1):
        rng = random.Random(sd); meta = Meta()
        for r in range(1, runs + 1):
            run = Run(meta, p, PLAYERS["yeni"], rng); turn, won = run.play()
            meta.gold += run.gold; meta.ore += run.ore; shop(meta, p)
            rows.setdefault(r, []).append((turn, run.gold, run.ore, run.time, meta.sword, meta.armor,
                                           sum(meta.tree.values()), won))
            if won: break
    print("sefer | n | tur | gold | ore | süre sn | kılıç | zırh | ağaç sv | kazanan%")
    for r, xs in rows.items():
        m = lambda i: statistics.mean(x[i] for x in xs)
        print(f"{r:5} | {len(xs):3} | {m(0):4.1f} | {m(1):5.0f} | {m(2):4.1f} | {m(3):4.0f} | "
              f"{m(4):4.1f} | {m(5):4.1f} | {m(6):4.1f} | {100 * sum(x[7] for x in xs) / len(xs):3.0f}")

if __name__ == "__main__":
    args = sys.argv[1:]
    seeds = int(args[args.index("--seeds") + 1]) if "--seeds" in args else 200
    profiles = [a for a in args if a in PLAYERS] or ["yeni"]
    for prof in profiles:
        report(profile=prof, seeds=seeds)
    if "--table" in args:
        table(seeds=seeds)
