namespace LastLantern.Combat.Hero
{
    /// <summary>Kahramanın tık beklemesi, oto-atak zamanlayıcısı ve kaçınma beklemesi. Saf C#.</summary>
    public sealed class HeroCombatState
    {
        private readonly HeroCombatConfig _config;

        public float AttackTimer { get; private set; }
        public float TapCooldownRemaining { get; private set; }
        public float DodgeCooldownRemaining { get; private set; }
        public float DodgeWindowRemaining { get; private set; }

        public bool IsDodging => DodgeWindowRemaining > 0f;
        public bool DodgeReady => DodgeCooldownRemaining <= 0f;
        public bool TapReady => TapCooldownRemaining <= 0f;
        public bool AutoAttackUnlocked => _config.autoAttackFraction > 0f;
        public float TapCooldown => _config.EffectiveTapCooldown;

        public HeroCombatState(HeroCombatConfig config)
        {
            _config = config;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            AttackTimer = CombatTime.CountDown(AttackTimer, deltaTime);
            TapCooldownRemaining = CombatTime.CountDown(TapCooldownRemaining, deltaTime);
            DodgeCooldownRemaining = CombatTime.CountDown(DodgeCooldownRemaining, deltaTime);
            DodgeWindowRemaining = CombatTime.CountDown(DodgeWindowRemaining, deltaTime);
        }

        /// <summary>
        /// Tık vuruşu: hazırsa beklemeyi başlatır ve true döner. Bekleme sürerken false döner;
        /// dokunuş kuyruğa alınmaz, bekleme bitince ayrıca vurmaz.
        /// </summary>
        public bool TryTap()
        {
            if (!TapReady) return false;
            TapCooldownRemaining = TapCooldown;
            return true;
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
