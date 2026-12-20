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
}
