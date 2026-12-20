namespace LastLantern.Combat.Enemies
{
    /// <summary>Bir düşmanın tura göre ölçeklenmiş değerleri.</summary>
    public readonly struct EnemyStats
    {
        public readonly float MaxHealth;
        public readonly float DamagePerHit;
        public readonly int Gold;

        public EnemyStats(float maxHealth, float damagePerHit, int gold)
        {
            MaxHealth = maxHealth;
            DamagePerHit = damagePerHit;
            Gold = gold;
        }
    }
}
