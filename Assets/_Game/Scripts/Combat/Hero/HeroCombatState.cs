namespace LastLantern.Combat.Hero
{
    /// <summary>Kahramanın oto-atak zamanlayıcısı ve kaçınma beklemesi. Saf C#.</summary>
    public sealed class HeroCombatState
    {
        private readonly HeroCombatConfig _config;

        public float AttackTimer { get; private set; }
        public float DodgeCooldownRemaining { get; private set; }
        public float DodgeWindowRemaining { get; private set; }

        public bool IsDodging => DodgeWindowRemaining > 0f;
        public bool DodgeReady => DodgeCooldownRemaining <= 0f;
        public bool AutoAttackUnlocked => _config.autoAttackFraction > 0f;

        public HeroCombatState(HeroCombatConfig config)
        {
            _config = config;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            AttackTimer = CombatTime.CountDown(AttackTimer, deltaTime);
            DodgeCooldownRemaining = CombatTime.CountDown(DodgeCooldownRemaining, deltaTime);
            DodgeWindowRemaining = CombatTime.CountDown(DodgeWindowRemaining, deltaTime);
        }

        /// <returns>Bu an oto-atak yapılmalıysa true. Kandil Ağacı'ndan açılmadıysa hiçbir zaman.</returns>
        public bool TryAutoAttack(bool hasTarget)
        {
            if (!AutoAttackUnlocked || !hasTarget || AttackTimer > 0f) return false;
            AttackTimer = _config.autoAttackInterval;
            return true;
        }

        public bool TryDodge()
        {
            if (!DodgeReady) return false;
            DodgeCooldownRemaining = _config.dodgeCooldown;
            DodgeWindowRemaining = _config.dodgeDuration;
            return true;
        }
    }
}
