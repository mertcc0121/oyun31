using System.Collections.Generic;
using System.Text;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>Bir seferin ve sonrasında yapılan alışverişin kaydı.</summary>
    public sealed class RunLog
    {
        public int Index;
        public bool Victory;
        public int Turn;
        public float Seconds;
        public int RunGold;
        public int TurnBonus;
        public int KandilBonus;
        public int Ore;
        public int Taps;
        public int Dodges;
        public int MineOffers;
        public int MinesEntered;
        public int OreMined;
        public readonly List<string> Bought = new List<string>();
        public int BankGold;
        public int BankOre;
        public int TreeLevels;
        public int SwordLevel;
        public int ArmorLevel;
    }

    /// <summary>Bot koşusunun raporu: sefer sefer tablo (Markdown).</summary>
    public static class CareerReport
    {
        public static string Format(IReadOnlyList<RunLog> logs)
        {
            var sb = new StringBuilder();
            sb.AppendLine("| Sefer | Tur | Süre (sn) | Sefer gold | Tur ödülü | Kandil bonusu | Ore | Maden (teklif / girilen) | Maden ore | Dokunuş | Kaçınma | Alınan yükseltmeler | Sonra banka (gold / ore) | Ağaç sv | Kılıç | Zırh |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (var log in logs)
            {
                var bought = log.Bought.Count == 0 ? "—" : string.Join(", ", log.Bought);
                sb.AppendLine($"| {log.Index} | {(log.Victory ? "zafer, " : "")}{log.Turn} | {log.Seconds:0} | {log.RunGold} | {log.TurnBonus} | {log.KandilBonus} | {log.Ore} "
                              + $"| {log.MineOffers} / {log.MinesEntered} | {log.OreMined} | {log.Taps} | {log.Dodges} | {bought} | {log.BankGold} / {log.BankOre} | {log.TreeLevels} | {log.SwordLevel} | {log.ArmorLevel} |");
            }
            return sb.ToString();
        }
    }
}
