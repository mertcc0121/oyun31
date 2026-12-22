using LastLantern.Combat.Enemies;

namespace LastLantern.Events
{
    /// <summary>Boss savaşı başladı: can barı gösterilir.</summary>
    public readonly struct BossStarted
    {
        public readonly string Name;
        public readonly float MaxHealth;

        public BossStarted(string name, float maxHealth)
        {
            Name = name;
            MaxHealth = maxHealth;
        }
    }

    /// <summary>Boss yeni bir faza girdi (1–3).</summary>
    public readonly struct BossPhaseChanged
    {
        public readonly int Phase;

        public BossPhaseChanged(int phase)
        {
            Phase = phase;
        }
    }

    /// <summary>Çamur dalgası hazırlanıyor: Seconds boyunca telegraph sürer, sonunda dalga vurur.</summary>
    public readonly struct BossWaveTelegraphStarted
    {
        public readonly float Seconds;

        public BossWaveTelegraphStarted(float seconds)
        {
            Seconds = seconds;
        }
    }

    /// <summary>Çamur dalgası vurdu.</summary>
    public readonly struct BossWaveReleased
    {
    }

    /// <summary>Faz 2'ye girildi: oda, düşmanları boss turunun çarpanıyla doğursun.</summary>
    public readonly struct BossSummonRequested
    {
        public readonly EnemyConfig Enemy;
        public readonly int Count;
        public readonly float Spacing;
        public readonly int Turn;

        public BossSummonRequested(EnemyConfig enemy, int count, float spacing, int turn)
        {
            Enemy = enemy;
            Count = count;
            Spacing = spacing;
            Turn = turn;
        }
    }

    /// <summary>Boss yenildi. Gold çarpansızdır; RunWallet Altın Avcısı'nı uygular.</summary>
    public readonly struct BossDefeated
    {
        public readonly int Gold;
        public readonly int Ore;

        public BossDefeated(int gold, int ore)
        {
            Gold = gold;
            Ore = ore;
        }
    }

    /// <summary>Fener ışığı bu çarpana insin ya da geri gelsin (1 = normal). Yalnızca görsel.</summary>
    public readonly struct LanternScaleChanged
    {
        public readonly float Scale;

        public LanternScaleChanged(float scale)
        {
            Scale = scale;
        }
    }

    /// <summary>Kampta oyuncu "Boss'a hazırım" dedi: kamp odayı bitirir.</summary>
    public readonly struct BossReadyRequested
    {
    }
}
