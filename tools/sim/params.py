"""Denge modeli parametreleri (spec 1.3, revizyon 2: HP akması + tık bekleme süresi)."""

P = dict(
    # kahraman (sefer başı, yükseltmesiz)
    max_hp=40, hp_drain=1.0,          # HP/sn; kampta ve menülerde durur
    tap_damage=6, tap_cooldown=1.5, tap_cooldown_min=0.5, crit_mult=2.0,
    dodge_time=0.4, dodge_cd=1.5, potion_heal=0.30, potion_cap=3,
    # tur akışı (sn)
    choose_time=1.5, walk_time=1.5, chest_time=4.0, camp_time=5.0,
    # tur ölçeklemesi
    hp_scale=0.14, dmg_scale=0.11, gold_scale=0.05, easy_turns=8, easy_rate=0.5,
    # açılım takvimi: ilk çıktığı tur
    unlock=dict(mine=3, chest=5, wolf=8, golem=14, thief=15),
    # savaş odası dilimleri: (son tur, min, maks, doğma aralığı sn)
    brackets=[(1, 1, 1, 3.0), (4, 2, 2, 5.0), (10, 2, 3, 2.5), (16, 3, 4, 2.0), (22, 4, 5, 1.6), (28, 5, 6, 1.3)],
    weights=dict(leech=4, wolf=2, golem=1),
    run_bonus=6, guarantee=True,      # sefer sonu: tur başına gold; garanti: en az en ucuz yükseltmeye yeter
    thief_chance=0.2, thief_steal=0.2,
    gold=dict(leech=2, wolf=4, golem=8, thief=12),
    # maden (dokunuş bekleme süresi madende yok)
    mine_time=6.0, vein_min=3, vein_max=5, vein_hp=12, pick_base=3,
    # sandık
    chest_zone=0.55, chest_perfect=0.12, chest_fail_share=0.25,
    chest_gold=(6, 2), chest_ore=(2, 7), chest_weights=dict(gold=50, ore=30, potion=20),
    # teklif
    offer_weights=dict(combat=50, mine=25, chest=25),
    # boss
    boss_hp=2500, boss_hit=6, boss_hit_every=1.2, boss_wave=15,
    boss_wave_every=(6.0, 4.0), boss_enrage=1.5, boss_gold=150, boss_ore=10,
)

ENEMY = {  # GDD §10 + asset'ler
    "leech": dict(hp=20, dmg=3, aps=1.0, delay=0.5, speed=1.6, rng=1.5, tele=False),
    "wolf":  dict(hp=45, dmg=6, aps=1.2, delay=0.4, speed=3.2, rng=1.5, tele=False),
    "golem": dict(hp=120, dmg=12, aps=0.5, delay=0.6, speed=1.0, rng=1.7, tele=True),
    "thief": dict(hp=60, dmg=4, aps=1.0, delay=0.4, speed=2.4, rng=1.5, tele=False),
}
SPAWN_DIST = 7.0

# Kandil Ağacı: ad -> (dal, etki/seviye, maks seviye, taban maliyet, büyüme, gereksinim)
# Seviye n'in maliyeti: round(taban * büyüme^n).
TREE = {
    "keskin":  ("Savaş", "tık hasarı +%10", 10, 5, 1.85, None),
    "cabuk":   ("Savaş", "tık bekleme −0,1 sn", 10, 6, 1.85, None),
    "kritik":  ("Savaş", "kritik şansı +%3", 8, 32, 1.85, ("keskin", 2)),
    "ruh":     ("Savaş", "oto-atak: 1 vuruş/sn, %30 + %10/sv tık hasarı", 5, 450, 1.8, ("cabuk", 3)),
    "beden":   ("Dayanıklılık", "maks HP +10", 10, 4, 1.85, None),
    "fitil":   ("Dayanıklılık", "HP akması −%10", 3, 8, 2.6, None),
    "nefes":   ("Dayanıklılık", "tur sonunda +2 HP", 5, 48, 1.85, ("beden", 2)),
    "cevik":   ("Dayanıklılık", "kaçınma bekleme −0,2 sn", 3, 40, 1.8, ("beden", 1)),
    "erzak":   ("Dayanıklılık", "sefere +1 iksirle başla", 2, 160, 2.5, ("beden", 4)),
    "altin":   ("Zenginlik", "gold +%10", 10, 8, 1.85, None),
    "kazma":   ("Zenginlik", "kazma gücü +1", 5, 20, 1.7, ("altin", 1)),
    "sandik":  ("Zenginlik", "sandık yeşil bölgesi +%15", 3, 32, 1.8, ("altin", 1)),
}

# Demirci: (taban gold, gold büyüme, taban ore, ore büyüme, maks seviye, etki/seviye)
SMITH = {
    "sword": (10, 1.85, 2, 1.3, 20, 3.0),     # tık hasarı +3
    "armor": (10, 1.85, 2, 1.3, 10, 0.04),    # alınan hasar −%4
}

PLAYERS = {
    # react: bekleme bitince dokunmaya kadar geçen süre (sn)
    "yeni": dict(react=0.25, acc=0.9, dodge=0.5, chase=0.5, chest=1.0, vein_tap=3.0, vein_acc=0.85, low_hp=0.4),
    "becerikli": dict(react=0.05, acc=0.97, dodge=0.9, chase=0.9, chest=1.4, vein_tap=5.0, vein_acc=0.95, low_hp=0.5),
}

P["tree"] = TREE
P["smith"] = SMITH
