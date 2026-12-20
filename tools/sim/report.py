"""Simülasyon raporu: sefer sefer tablo ve özet ölçümler (roguelite_sim.py kullanır)."""
import statistics


def target(run):
    return run + 1 if run <= 10 else 11 + (run - 10) / 2


def report(logs, runs, tree_gold):
    print("sefer | ort tur | hedef | süre sn | gold | ore | alınan | ağaç+ekipman sv | takılma% | kazanan%")
    total_time = 0.0
    first_boss = []
    for log in logs:
        first_boss.append(next((i + 1 for i, x in enumerate(log) if x[0] == 30), None))
    for r in range(runs):
        xs = [log[r] for log in logs]
        stall = sum(1 for log in logs if r >= 2 and log[r][0] == log[r - 1][0] == log[r - 2][0] and log[r][0] < 30)
        m = lambda i: statistics.mean(x[i] for x in xs)
        total_time += m(2)
        flag = " ◄ takılma" if stall / len(logs) > 0.25 else ""
        print(f"{r + 1:5} | {m(0):6.1f} | {target(r + 1):5.1f} | {m(2):6.0f} | {m(3):5.0f} | {m(4):4.1f} | "
              f"{m(5):5.1f} (min {min(x[5] for x in xs)}) | {m(6):5.1f} | {100 * stall / len(logs):4.0f} | "
              f"{100 * sum(x[1] for x in xs) / len(xs):3.0f}{flag}")
    first = [log[0][0] for log in logs]
    print(f"İlk sefer: ort {statistics.mean(first):.2f}. tur, 1. turda ölen %{100 * sum(1 for t in first if t == 1) / len(first):.0f}")
    reached = [x for x in first_boss if x]
    print(f"Boss'a ilk ulaşma: ort {statistics.mean(reached):.1f}. sefer, medyan {sorted(reached)[len(reached) // 2]}, "
          f"ulaşamayan {len(first_boss) - len(reached)}/{len(first_boss)}" if reached else "Boss'a ulaşan yok")
    to_boss = [sum(x[2] for x in log[:fb]) for log, fb in zip(logs, first_boss) if fb]
    if to_boss: print(f"Boss'a kadar oyun süresi: ort {statistics.mean(to_boss) / 3600:.2f} saat (sefer süreleri toplamı)")
    fill = [log[fb - 1][7] for log, fb in zip(logs, first_boss) if fb]
    if fill: print(f"Boss'a ilk ulaşınca Kandil Ağacı doluluğu: ort %{100 * statistics.mean(fill):.0f}, en yüksek %{100 * max(fill):.0f}")
    print(f"{runs} sefer toplam süre: {total_time / 3600:.2f} saat · Ağacın tamamı {tree_gold} gold")
