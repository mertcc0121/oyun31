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

    /// <summary>HP 0'a indi; sefer bitti.</summary>
    public readonly struct HeroDied
    {
    }
}
