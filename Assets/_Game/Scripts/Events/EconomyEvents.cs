namespace LastLantern.Events
{
    /// <summary>Seferde toplanan gold değişti.</summary>
    public readonly struct GoldChanged
    {
        public readonly int RunTotal;

        public GoldChanged(int runTotal)
        {
            RunTotal = runTotal;
        }
    }

    /// <summary>Bir düşman (Fener Hırsızı) sefer gold'unun bir oranını çalmak istiyor.</summary>
    public readonly struct GoldTheftRequested
    {
        public readonly int EnemyId;
        public readonly float Fraction;

        public GoldTheftRequested(int enemyId, float fraction)
        {
            EnemyId = enemyId;
            Fraction = fraction;
        }
    }

    /// <summary>Gold çalındı; miktar çalan düşmana bildirilir.</summary>
    public readonly struct GoldStolen
    {
        public readonly int EnemyId;
        public readonly int Amount;

        public GoldStolen(int enemyId, int amount)
        {
            EnemyId = enemyId;
            Amount = amount;
        }
    }

    /// <summary>Çalınan gold geri verilmek isteniyor (Hırsız kaçmadan öldü).</summary>
    public readonly struct GoldReturnRequested
    {
        public readonly int Amount;

        public GoldReturnRequested(int amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Düşman dışı bir kaynaktan (sandık) gold kazanıldı.</summary>
    public readonly struct GoldGained
    {
        public readonly int Amount;

        public GoldGained(int amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Ore kazanıldı (maden, sandık).</summary>
    public readonly struct OreGained
    {
        public readonly int Amount;

        public OreGained(int amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Seferde toplanan ore değişti.</summary>
    public readonly struct OreChanged
    {
        public readonly int RunTotal;

        public OreChanged(int runTotal)
        {
            RunTotal = runTotal;
        }
    }

    /// <summary>
    /// Sefer bittikten sonraki hesap: seferde toplanan gold, sefer sonu ödülü, yükseltme garantisinin
    /// eklediği Kandil bonusu (1.3c) ve ore. Boss ödülü ayrıca gösterilir; gold'u RunGold içindedir.
    /// Sefer sonu paneli bunu gösterir.
    /// </summary>
    public readonly struct RunSummary
    {
        public readonly bool Victory;
        public readonly int Turn;
        public readonly int RunGold;
        public readonly int TurnBonus;
        public readonly int KandilBonus;
        public readonly int Ore;
        public readonly int BossGold;
        public readonly int BossOre;

        public RunSummary(bool victory, int turn, int runGold, int turnBonus, int kandilBonus, int ore,
            int bossGold = 0, int bossOre = 0)
        {
            Victory = victory;
            Turn = turn;
            RunGold = runGold;
            TurnBonus = turnBonus;
            KandilBonus = kandilBonus;
            Ore = ore;
            BossGold = bossGold;
            BossOre = bossOre;
        }

        public int TotalGold => RunGold + TurnBonus + KandilBonus;
    }
}
