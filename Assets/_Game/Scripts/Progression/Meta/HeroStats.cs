namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Bir seferin kahraman değerleri: taban ayarlar + kılıç, zırh ve Kandil Ağacı'nın o seferdeki etkisi.
    /// Sefer başında bir kez kurulur; sistemler taban ayarlar yerine bunu okur.
    /// </summary>
    public sealed class HeroStats
    {
        /// <summary>Tık hasarı: (taban + kılıç) × Keskin Bilek çarpanı.</summary>
        public float TapDamage;

        /// <summary>Tık bekleme süresi (sn); alt sınır HeroCombatConfig.tapCooldownMin.</summary>
        public float TapCooldown;

        public float CritChance;
        public float CritMultiplier;

        /// <summary>Oto-atağın tık hasarının ne kadarı vurduğu. 0 = oto-atak kapalı (Fener Ruhu alınmamış).</summary>
        public float AutoAttackFraction;

        /// <summary>Kaçınma bekleme süresi (sn).</summary>
        public float DodgeCooldown;

        public float MaxHealth;

        /// <summary>Alınan hasarın azalma oranı (zırh).</summary>
        public float Armor;

        /// <summary>Saniyede akan HP; Fitil düğümü azaltır.</summary>
        public float DrainPerSecond;

        /// <summary>Her tur sonunda geri gelen HP (Nefes).</summary>
        public float RegenPerTurn;

        public int StartingPotions;

        /// <summary>Gold kazancı çarpanı (Altın Avcısı). Sefer sonu ödülüne uygulanmaz.</summary>
        public float GoldMultiplier;

        /// <summary>Kazma gücü (taban + Kazma Ustası).</summary>
        public float PickPower;

        /// <summary>Sandık yeşil bölgesi genişlik çarpanı (Sandık Gözü).</summary>
        public float ChestZone;
    }
}
