namespace LastLantern.Events
{
    /// <summary>Kahraman bir odanın giriş çizgisini geçti. Index 0'dan başlar.</summary>
    public readonly struct RoomEntered
    {
        public readonly int Index;
        public readonly float HeroZ;

        public RoomEntered(int index, float heroZ)
        {
            Index = index;
            HeroZ = heroZ;
        }
    }

    /// <summary>Bir savaş odasında savaş başladı; kahraman durur.</summary>
    public readonly struct CombatStarted
    {
        public readonly int RoomIndex;

        public CombatStarted(int roomIndex)
        {
            RoomIndex = roomIndex;
        }
    }

    /// <summary>Odadaki savaş bitti; kahraman yürümeye devam eder.</summary>
    public readonly struct RoomCleared
    {
        public readonly int RoomIndex;

        public RoomCleared(int roomIndex)
        {
            RoomIndex = roomIndex;
        }
    }

    /// <summary>Sefer içi Kıvılcım toplamı değişti.</summary>
    public readonly struct SparksChanged
    {
        public readonly int Total;

        public SparksChanged(int total)
        {
            Total = total;
        }
    }

    /// <summary>Yağ geri verilmek isteniyor (ör. öldürülen Fener Hırsızı).</summary>
    public readonly struct OilRestoreRequested
    {
        public readonly float Amount;

        public OilRestoreRequested(float amount)
        {
            Amount = amount;
        }
    }
}
