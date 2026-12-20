namespace LastLantern.Events
{
    /// <summary>Yağ miktarı değişti.</summary>
    public readonly struct OilChanged
    {
        public readonly float Current;
        public readonly float Max;
        public readonly float DrainPerSecond;

        public OilChanged(float current, float max, float drainPerSecond)
        {
            Current = current;
            Max = max;
            DrainPerSecond = drainPerSecond;
        }

        public float Normalized => Max > 0f ? Current / Max : 0f;
    }

    /// <summary>Yağ 0'a indi; sefer bitti.</summary>
    public readonly struct OilDepleted
    {
    }

    /// <summary>Bir kaynak fenere hasar vermek istiyor.</summary>
    public readonly struct DamageRequested
    {
        public readonly float Amount;

        public DamageRequested(float amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Kahraman bir yağ şişesi topladı. Miktar OilConfig'ten gelir.</summary>
    public readonly struct OilBottleCollected
    {
    }
}
