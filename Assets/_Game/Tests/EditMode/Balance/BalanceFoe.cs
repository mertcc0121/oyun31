using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Simülasyondaki bir düşman: gerçek EnemyState ve EnemyBrain. Konum, yalnızca kahramana ileri
    /// uzaklığıdır (metre); Python modelindeki "dist".
    /// </summary>
    internal sealed class BalanceFoe
    {
        public readonly EnemyConfig Config;
        public readonly EnemyState State;
        public readonly EnemyBrain Brain;

        /// <summary>Tur çarpanı uygulanmış, vuruş başına hasar.</summary>
        public readonly float DamagePerHit;

        /// <summary>Tur çarpanı uygulanmış, yuvarlanmamış gold (oyun bunu doğduğunda tam sayıya yuvarlar).</summary>
        public readonly float GoldValue;

        /// <summary>Bu saniyede doğar (odanın başından itibaren).</summary>
        public readonly float SpawnAt;

        public float Distance;
        public bool Alive = true;

        /// <summary>Bu telegraph için karar verildi mi ve kaçınılacak mı.</summary>
        public bool WasTelegraphing;
        public bool WillDodge;

        public BalanceFoe(EnemyConfig config, float maxHealth, float damagePerHit, int gold, float goldValue, float spawnAt,
            float distance)
        {
            Config = config;
            State = new EnemyState(0, maxHealth, gold);
            GoldValue = goldValue;
            Brain = new EnemyBrain(config, State);
            DamagePerHit = damagePerHit;
            SpawnAt = spawnAt;
            Distance = distance;
        }
    }

    /// <summary>Simülasyondaki boss: gerçek BossBrain ve EnemyState; dalga için kaçınma kararı.</summary>
    internal sealed class BalanceBoss
    {
        public readonly EnemyState State;
        public readonly BossBrain Brain;
        public bool WasTelegraphing;
        public bool DodgeWave;

        public BalanceBoss(BossConfig config)
        {
            State = new EnemyState(BossEnemy.Id, config.maxHealth, 0);
            Brain = new BossBrain(config, State);
        }
    }
}
