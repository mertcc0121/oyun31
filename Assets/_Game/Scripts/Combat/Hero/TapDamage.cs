namespace LastLantern.Combat.Hero
{
    /// <summary>Dokunuş ve oto-atak hasarı. Saf C#.</summary>
    public static class TapDamage
    {
        /// <param name="roll">0–1 arası rastgele sayı; critChance'tan küçükse kritik.</param>
        public static float Tap(HeroCombatConfig config, float roll)
        {
            var crit = roll < config.critChance;
            return config.tapDamage * (crit ? config.critMultiplier : 1f);
        }

        public static bool IsCrit(HeroCombatConfig config, float roll)
        {
            return roll < config.critChance;
        }

        public static float Auto(HeroCombatConfig config)
        {
            return config.tapDamage * config.autoAttackFraction;
        }
    }
}
