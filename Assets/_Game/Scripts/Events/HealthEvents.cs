namespace LastLantern.Events
{
    /// <summary>Kahramana hasar uygulanmak isteniyor (kaçınma süzgecinden geçmiş, zırh öncesi).</summary>
    public readonly struct HeroDamageRequested
    {
        public readonly float Amount;

        public HeroDamageRequested(float amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Kahraman hasar aldı: zırhtan sonra gerçekte düşen HP. Zamanla akma sayılmaz.</summary>
    public readonly struct HeroDamaged
    {
        public readonly float Amount;

        public HeroDamaged(float amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Kahraman iyileştirilmek isteniyor. Full ise maksimuma doldurulur.</summary>
    public readonly struct HeroHealRequested
    {
        public readonly float Amount;
        public readonly bool Full;

        public HeroHealRequested(float amount, bool full)
        {
            Amount = amount;
            Full = full;
        }
    }

    /// <summary>Kahramanın HP'si değişti.</summary>
    public readonly struct HeroHealthChanged
    {
        public readonly float Current;
        public readonly float Max;

        public HeroHealthChanged(float current, float max)
        {
            Current = current;
            Max = max;
        }

        public float Normalized => Max > 0f ? Current / Max : 0f;
    }

    /// <summary>HP 0'a indi; sefer bitti. Abandoned: ölmedi, oyuncu seferi kendisi bitirdi.</summary>
    public readonly struct HeroDied
    {
        public readonly bool Abandoned;

        public HeroDied(bool abandoned)
        {
            Abandoned = abandoned;
        }
    }

    /// <summary>HP akması duraklatılsın (kamp, menü, sefer sonu) ya da sürsün.</summary>
    public readonly struct HpDrainPaused
    {
        public readonly bool Paused;

        public HpDrainPaused(bool paused)
        {
            Paused = paused;
        }
    }

    /// <summary>İksir kullanılmak isteniyor (iksir düğmesi).</summary>
    public readonly struct PotionUseRequested
    {
    }

    /// <summary>İksir kazanıldı (sandık).</summary>
    public readonly struct PotionGained
    {
        public readonly int Amount;

        public PotionGained(int amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Envanterdeki iksir sayısı değişti.</summary>
    public readonly struct PotionsChanged
    {
        public readonly int Count;
        public readonly int Max;

        public PotionsChanged(int count, int max)
        {
            Count = count;
            Max = max;
        }
    }
}
