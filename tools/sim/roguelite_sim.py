"""Last Lantern roguelite denge modeli (spec 1.3, revizyon 2).

Oyun kodunu çalıştırmayan hızlı tasarım modeli: HP akması, tık bekleme süresi, açılım
takvimi, Kandil Ağacı ve Demirci ile yeni/becerikli botları sefer sefer oynatır.

Kullanım:  python tools/sim/roguelite_sim.py [yeni] [becerikli] [--seeds 200] [--runs 60]

Tablo sütunları: sefer no, ortalama ulaşılan tur, hedef tur, sefer süresi, seferde kazanılan gold
(sefer sonu ödülü dahil) ve ore, seferden sonra alınan yükseltme, toplam seviye, son 3 seferi aynı
turda bitenlerin oranı (takılma) ve boss'u yenenlerin oranı.
"""
import math, random, statistics, sys
from multiprocessing import Pool
from params import P, ENEMY, SPAWN_DIST, PLAYERS

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")
DT = 0.1


def level(turn, p):
    easy = min(turn, p["easy_turns"]) - 1
    return easy * p["easy_rate"] + max(0, turn - p["easy_turns"])


class Meta:
    def __init__(s):
        s.gold = 0; s.ore = 0
        s.lv = {k: 0 for k in list(P["tree"]) + list(P["smith"])}


def stats(m, p):
    t = m.lv; SMITH = p["smith"]
    return dict(
        tap=(p["tap_damage"] + SMITH["sword"][5] * t["sword"]) * (1 + 0.10 * t["keskin"]),
        tap_cd=max(p["tap_cooldown_min"], p["tap_cooldown"] - 0.1 * t["cabuk"]),
        crit=0.03 * t["kritik"],
        auto=(0.3 + 0.1 * (t["ruh"] - 1)) if t["ruh"] else 0.0,
        max_hp=p["max_hp"] + 10 * t["beden"],
        drain=p["hp_drain"] * (1 - 0.10 * t["fitil"]),
        regen=2 * t["nefes"],
        gold_mult=1 + 0.10 * t["altin"],
        pick=p["pick_base"] + t["kazma"],
        chest_zone=1 + 0.15 * t["sandik"],
        potions=t["erzak"],
        armor=SMITH["armor"][5] * t["armor"],
    )


def offer(rng, p, turn):
    u = p["unlock"]
    types = ["combat"]
    for _ in range(2):
        w = {"combat": p["offer_weights"]["combat"]}
        if turn >= u["mine"] and "mine" not in types: w["mine"] = p["offer_weights"]["mine"]
        if turn >= u["chest"]: w["chest"] = p["offer_weights"]["chest"]
        types.append(rng.choices(list(w), weights=list(w.values()))[0])
    rng.shuffle(types)
    return types


def plan_combat(rng, turn, p):
    for last, lo, hi, interval in p["brackets"]:
        if turn <= last: break
    pool = {k: v for k, v in p["weights"].items() if turn >= p["unlock"].get(k, 1)}
    n = rng.randint(lo, hi)
    kinds = rng.choices(list(pool), weights=list(pool.values()), k=n)
    if turn >= p["unlock"]["thief"] and rng.random() < p["thief_chance"]:
        kinds[rng.randrange(n)] = "thief"
    return kinds, interval


class Run:
    def __init__(s, meta, p, pl, rng):
        s.m, s.p, s.pl, s.rng = meta, p, pl, rng
        s.st = stats(meta, p)
        s.hp = s.st["max_hp"]; s.potions = s.st["potions"]
        s.gold = 0; s.ore = 0; s.time = 0.0; s.dead = False

    def drain(s, seconds):
        """Zaman geçer: HP akar. Ölürse True."""
        s.time += seconds
        s.hp -= s.st["drain"] * seconds
        s.potion_check()
        if s.hp <= 0: s.dead = True
        return s.dead

    def potion_check(s):
        if s.hp < s.st["max_hp"] * 0.3 and s.potions > 0:
            s.potions -= 1; s.hp = min(s.st["max_hp"], s.hp + s.st["max_hp"] * s.p["potion_heal"])

    def hurt(s, amount, turn, telegraphed=False):
        if telegraphed and s.rng.random() < s.pl["dodge"]: return
        s.hp -= amount * (1 + s.p["dmg_scale"] * level(turn, s.p)) * (1 - s.st["armor"])
        s.potion_check()
        if s.hp <= 0: s.dead = True

    def roll(s, dmg):
        return dmg * (s.p["crit_mult"] if s.rng.random() < s.st["crit"] else 1)

    def combat(s, turn, kinds, interval):
        p = s.p
        mult = 1 + p["hp_scale"] * level(turn, p)
        foes = [dict(ENEMY[k], kind=k, hp=ENEMY[k]["hp"] * mult, spawn=i * interval, dist=SPAWN_DIST,
                     cd=ENEMY[k]["delay"], alive=True, stolen=0, flee=None) for i, k in enumerate(kinds)]
        t = 0.0; tap_ready = 0.0; auto_cd = 1.0; chase = None
        while True:
            live = [e for e in foes if e["alive"] and e["spawn"] <= t]
            if not live and not any(e["alive"] for e in foes): return
            for e in live:
                if e["flee"] is not None:
                    e["flee"] -= DT
                    if e["flee"] <= 0: e["alive"] = False
                    continue
                if e["dist"] > e["rng"]:
                    e["dist"] = max(e["rng"], e["dist"] - e["speed"] * DT); continue
                e["cd"] -= DT
                if e["cd"] <= 0:
                    e["cd"] += 1 / e["aps"]
                    if e["kind"] == "thief":
                        steal = math.floor(s.gold * p["thief_steal"])
                        s.gold -= steal; e["stolen"] = steal; e["flee"] = 5.0
                        s.hurt(e["dmg"], turn)
                        chase = e if s.rng.random() < s.pl["chase"] else None
                    else:
                        s.hurt(e["dmg"], turn, e["tele"])
            if s.dead or s.drain(DT): return
            if live:
                tgt = chase if (chase and chase["alive"]) else min(live, key=lambda e: e["dist"])
                if t >= tap_ready:
                    tap_ready = t + s.st["tap_cd"] + s.pl["react"]
                    if s.rng.random() < s.pl["acc"]: tgt["hp"] -= s.roll(s.st["tap"])
                auto_cd -= DT
                if s.st["auto"] > 0 and auto_cd <= 0:
                    auto_cd += 1.0
                    min(live, key=lambda e: e["dist"])["hp"] -= s.st["tap"] * s.st["auto"]
                for e in live:
                    if e["hp"] <= 0 and e["alive"]:
                        e["alive"] = False
                        s.gold += round(p["gold"][e["kind"]] * (1 + p["gold_scale"] * (turn - 1)) * s.st["gold_mult"])
                        s.gold += e["stolen"]
            t += DT
            if t > 240: s.dead = True; return

    def boss(s):
        p = s.p
        hp = p["boss_hp"]; t = 0.0; hit_cd = p["boss_hit_every"]; wave_cd = p["boss_wave_every"][0]
        tap_ready = 0.0; auto_cd = 1.0; summoned = False
        while hp > 0:
            frac = hp / p["boss_hp"]
            phase = 1 if frac > 0.6 else (2 if frac > 0.25 else 3)
            if phase >= 2 and not summoned:
                summoned = True
                s.combat(30, ["leech", "leech"], 0.5)
                if s.dead: return False
            hit_cd -= DT * (p["boss_enrage"] if phase == 3 else 1.0); wave_cd -= DT
            if hit_cd <= 0:
                hit_cd += p["boss_hit_every"]; s.hp -= p["boss_hit"] * (1 - s.st["armor"])
            if wave_cd <= 0:
                wave_cd += p["boss_wave_every"][0 if phase == 1 else 1]
                if s.rng.random() >= s.pl["dodge"]: s.hp -= p["boss_wave"] * (1 - s.st["armor"])
            if s.drain(DT): return False
            if t >= tap_ready:
                tap_ready = t + s.st["tap_cd"] + s.pl["react"]
                if s.rng.random() < s.pl["acc"]: hp -= s.roll(s.st["tap"])
            auto_cd -= DT
            if s.st["auto"] > 0 and auto_cd <= 0:
                auto_cd += 1.0; hp -= s.st["tap"] * s.st["auto"]
            t += DT
            if t > 600: s.dead = True; return False
        s.gold += round(p["boss_gold"] * s.st["gold_mult"]); s.ore += p["boss_ore"]
        return True

    def mine(s, turn):
        p = s.p
        veins = s.rng.randint(p["vein_min"], p["vein_max"])
        need = math.ceil(p["vein_hp"] / s.st["pick"])
        good = sum(1 for _ in range(int(p["mine_time"] * s.pl["vein_tap"])) if s.rng.random() < s.pl["vein_acc"])
        s.ore += min(veins, good // need) * (1 + turn // 10)
        s.drain(p["mine_time"])

    def chest(s, turn):
        p = s.p
        zone = min(0.95, p["chest_zone"] * s.pl["chest"] * s.st["chest_zone"])
        share = 1.0 if s.rng.random() < zone else p["chest_fail_share"]
        if share == 1.0 and s.rng.random() < p["chest_perfect"] * s.pl["chest"]: share = 2.0
        k = s.rng.choices(list(p["chest_weights"]), weights=list(p["chest_weights"].values()))[0]
        if k == "gold": s.gold += round((p["chest_gold"][0] + p["chest_gold"][1] * turn) * s.st["gold_mult"] * share)
        elif k == "ore": s.ore += math.floor((p["chest_ore"][0] + turn // p["chest_ore"][1]) * share)
        elif share >= 1: s.potions = min(p["potion_cap"], s.potions + int(share))
        s.drain(p["chest_time"])

    def play(s):
        p = s.p
        for turn in range(1, 29):
            if s.drain(p["choose_time"] + p["walk_time"]): return turn, False
            opts = offer(s.rng, p, turn)
            safe = [o for o in opts if o != "combat"]
            if s.hp < s.st["max_hp"] * s.pl["low_hp"] and safe:
                choice = "chest" if "chest" in safe else "mine"
            else:
                choice = s.rng.choices(opts, weights=[p["offer_weights"][o] for o in opts])[0]
            if choice == "combat": s.combat(turn, *plan_combat(s.rng, turn, p))
            elif choice == "mine": s.mine(turn)
            else: s.chest(turn)
            if s.dead: return turn, False
            s.hp = min(s.st["max_hp"], s.hp + s.st["regen"])
        s.hp = s.st["max_hp"]; s.time += p["camp_time"]       # 29: kamp, akma durur
        if s.drain(p["walk_time"]): return 30, False
        return 30, s.boss()


def cost(base, growth, lv):
    """Seviye lv'den lv+1'e çıkış fiyatı: taban·büyüme^lv."""
    return round(base * growth ** lv)


def offers(meta, p):
    out = []; TREE = p["tree"]; SMITH = p["smith"]
    for k, (_, _, mx, base, g, req) in TREE.items():
        lv = meta.lv[k]
        if lv < mx and (req is None or meta.lv[req[0]] >= req[1]):
            out.append((k, cost(base, g, lv), 0))
    for k, (gb, gg, ob, og, mx, _) in SMITH.items():
        lv = meta.lv[k]
        if lv < mx: out.append((k, cost(gb, gg, lv), cost(ob, og, lv)))
    return out


def shop(meta, p):
    """Yeni oyuncu: parası yeten en ucuz yükseltmeyi alır, bitene kadar tekrarlar."""
    bought = 0
    while True:
        ok = [c for c in offers(meta, p) if c[1] <= meta.gold and c[2] <= meta.ore]
        if not ok: return bought
        k, g, o = min(ok, key=lambda c: (c[1], c[0]))
        meta.gold -= g; meta.ore -= o; meta.lv[k] += 1; bought += 1


def run_bonus(p, turn):
    """Sefer sonu ödülü: ulaşılan tur başına gold."""
    return p["run_bonus"] * turn


def career(args):
    seed, profile, runs, p = args
    rng = random.Random(seed); meta = Meta(); log = []
    for r in range(1, runs + 1):
        run = Run(meta, p, PLAYERS[profile], rng)
        turn, won = run.play()
        meta.gold += run.gold + run_bonus(p, turn); meta.ore += run.ore
        if p["guarantee"]:   # garanti: ödül en az en ucuz açık yükseltmeye yetsin
            cheap = [g for _, g, o in offers(meta, p) if o <= meta.ore]
            if cheap: meta.gold = max(meta.gold, min(cheap))
        bought = shop(meta, p)
        tree_lv = sum(meta.lv[k] for k in p["tree"]); tree_max = sum(v[2] for v in p["tree"].values())
        log.append((turn, won, run.time, run.gold + run_bonus(p, turn), run.ore, bought, sum(meta.lv.values()), tree_lv / tree_max))
    return log


def simulate(profile="yeni", seeds=200, runs=60, p=P):
    with Pool() as pool:
        return pool.map(career, [(sd, profile, runs, p) for sd in range(1, seeds + 1)])


def tree_total(p=P):
    return sum(cost(b, g, i) for (_, _, mx, b, g, _) in p["tree"].values() for i in range(mx))


if __name__ == "__main__":
    from report import report
    a = sys.argv[1:]
    seeds = int(a[a.index("--seeds") + 1]) if "--seeds" in a else 200
    runs = int(a[a.index("--runs") + 1]) if "--runs" in a else 60
    for prof in [x for x in a if x in PLAYERS] or ["yeni"]:
        print(f"\n[{prof}] {seeds} seed, {runs} sefer")
        report(simulate(prof, seeds, runs), runs, tree_total())
