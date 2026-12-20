using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>Gelen vuruşun kahramana isabet edip etmediğine karar verir. Saf C#.</summary>
    public sealed class DefenseModel
    {
        public float DodgeWindowRemaining { get; private set; }
        public bool Invulnerable { get; set; }

        public bool IsDodging => DodgeWindowRemaining > 0f;

        public void StartDodge(float duration)
        {
            DodgeWindowRemaining = Mathf.Max(DodgeWindowRemaining, duration);
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f) DodgeWindowRemaining = CombatTime.CountDown(DodgeWindowRemaining, deltaTime);
        }

        /// <returns>Kahramana geçen hasar; kaçınma ya da ölümsüzlükte 0.</returns>
        public float Resolve(float damage)
        {
            if (damage <= 0f || Invulnerable || IsDodging) return 0f;
            return damage;
        }
    }
}
