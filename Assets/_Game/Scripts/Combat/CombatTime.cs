namespace LastLantern.Combat
{
    /// <summary>Savaş sayaçları için ortak zaman yardımcıları.</summary>
    public static class CombatTime
    {
        /// <summary>Bunun altında kalan süre bitmiş sayılır; kayan nokta artığı bir kare fazla sürmesin.</summary>
        public const float Epsilon = 1e-4f;

        /// <summary>
        /// Menzil karşılaştırmasındaki pay (metre). Düşman tam menzil mesafesine sabitlendiğinde
        /// kayan nokta artığı onu "menzil dışı" göstermesin.
        /// </summary>
        public const float RangeTolerance = 0.01f;

        /// <summary>Sayaçtan süre düşer; sıfıra çok yakınsa tam sıfır döndürür.</summary>
        public static float CountDown(float remaining, float deltaTime)
        {
            var next = remaining - deltaTime;
            return next <= Epsilon ? 0f : next;
        }
    }
}
