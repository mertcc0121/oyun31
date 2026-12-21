namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Yükseltme fiyatı: seviye n'den n+1'e çıkış = taban × büyümeⁿ, yuvarlanmış (GDD bölüm 13). Saf C#.
    /// Yuvarlama Python denge modelindeki round() ile aynıdır: yarım değerlerde çift sayıya gider,
    /// yani 10 × 1,85 = 18,5 → 18. Bunun için hesap çift duyarlıklı yapılır ve büyüme,
    /// float gösterim hatasından (1,85f = 1,85000002) arındırılmış haliyle kullanılır.
    /// </summary>
    public static class UpgradeCost
    {
        private const int GrowthDigits = 6;

        public static int Price(int baseValue, float growth, int level)
        {
            if (baseValue <= 0) return 0;
            if (level <= 0) return baseValue;

            var cleanGrowth = System.Math.Round((double)growth, GrowthDigits);
            var value = baseValue * System.Math.Pow(cleanGrowth, level);
            return (int)System.Math.Round(value, System.MidpointRounding.ToEven);
        }
    }
}
