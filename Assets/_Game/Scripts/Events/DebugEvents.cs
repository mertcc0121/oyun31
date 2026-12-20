namespace LastLantern.Events
{
    /// <summary>Debug: bu odayı ödülsüz bitir.</summary>
    public readonly struct SkipRoomRequested
    {
    }

    /// <summary>Debug: odadaki tüm düşmanları öldür (gold verilir).</summary>
    public readonly struct KillAllEnemiesRequested
    {
    }

    /// <summary>Debug: kahraman düşman vuruşlarından etkilenmesin.</summary>
    public readonly struct InvulnerabilityToggled
    {
        public readonly bool Enabled;

        public InvulnerabilityToggled(bool enabled)
        {
            Enabled = enabled;
        }
    }
}
