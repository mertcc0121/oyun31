namespace LastLantern.Tests.PlayMode
{
    /// <summary>
    /// Botun oyuncu profili. Sayılar tools/sim/params.py'deki "yeni" oyuncu profiline eşittir; böylece
    /// oyun içi bot ile Python denge modeli aynı varsayımla oynar.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class CareerBotProfile
    {
        public readonly float ReactSeconds;
        public readonly float TapAccuracy;
        public readonly float DodgeChance;
        public readonly float ChaseThiefChance;
        public readonly float ChestSuccess;
        public readonly float VeinTapsPerSecond;
        public readonly float VeinAccuracy;
        public readonly float LowHealthForSafeRoom;
        public readonly float PotionBelow;

        /// <summary>Kartlar gösterildikten sonra seçim yapana kadar geçen süre (Python: choose_time).</summary>
        public readonly float ChooseSeconds;

        /// <summary>True ise maden teklif edilince her zaman maden seçilir (ore ekonomisi kontrolü için).</summary>
        public readonly bool AlwaysTakeMine;

        /// <summary>True ise Savaş kartı teklif edilince her zaman o seçilir (tam sefer testi: Golem ve Hırsız görülsün).</summary>
        public readonly bool AlwaysTakeCombat;

        /// <summary>Telegraph başladıktan kaç saniye sonra kaçınılır: vuruştan hemen önce, pencere vuruşu kapsasın.</summary>
        public readonly float DodgeLeadSeconds;

        public CareerBotProfile(float reactSeconds, float tapAccuracy, float dodgeChance, float chaseThiefChance,
            float chestSuccess, float veinTapsPerSecond, float veinAccuracy, float lowHealthForSafeRoom,
            float potionBelow, float chooseSeconds, float dodgeLeadSeconds, bool alwaysTakeMine = false,
            bool alwaysTakeCombat = false)
        {
            ReactSeconds = reactSeconds;
            TapAccuracy = tapAccuracy;
            DodgeChance = dodgeChance;
            ChaseThiefChance = chaseThiefChance;
            ChestSuccess = chestSuccess;
            VeinTapsPerSecond = veinTapsPerSecond;
            VeinAccuracy = veinAccuracy;
            LowHealthForSafeRoom = lowHealthForSafeRoom;
            PotionBelow = potionBelow;
            ChooseSeconds = chooseSeconds;
            DodgeLeadSeconds = dodgeLeadSeconds;
            AlwaysTakeMine = alwaysTakeMine;
            AlwaysTakeCombat = alwaysTakeCombat;
        }

        public static readonly CareerBotProfile NewPlayer = new CareerBotProfile(
            reactSeconds: 0.25f, tapAccuracy: 0.90f, dodgeChance: 0.50f, chaseThiefChance: 0.50f,
            chestSuccess: 0.55f, veinTapsPerSecond: 3f, veinAccuracy: 0.85f, lowHealthForSafeRoom: 0.40f,
            potionBelow: 0.30f, chooseSeconds: 1.5f, dodgeLeadSeconds: 0.45f);

        /// <summary>Yeni oyuncu, ama maden teklif edilince her zaman madene girer.</summary>
        public static readonly CareerBotProfile NewPlayerMineEveryTime = new CareerBotProfile(
            reactSeconds: 0.25f, tapAccuracy: 0.90f, dodgeChance: 0.50f, chaseThiefChance: 0.50f,
            chestSuccess: 0.55f, veinTapsPerSecond: 3f, veinAccuracy: 0.85f, lowHealthForSafeRoom: 0.40f,
            potionBelow: 0.30f, chooseSeconds: 1.5f, dodgeLeadSeconds: 0.45f, alwaysTakeMine: true);

        /// <summary>
        /// Tam sefer testi: yeni oyuncu, ama Savaş kartını seçer, her telegraph'ta kaçınır ve her Hırsız'ı
        /// kovalar; Golem, Hırsız, kaçınma ve kovalamaca tam seferde belirlilikle görülsün diye.
        /// </summary>
        public static readonly CareerBotProfile FullRun = new CareerBotProfile(
            reactSeconds: 0.25f, tapAccuracy: 0.90f, dodgeChance: 1f, chaseThiefChance: 1f,
            chestSuccess: 0.55f, veinTapsPerSecond: 3f, veinAccuracy: 0.85f, lowHealthForSafeRoom: 0.40f,
            potionBelow: 0.30f, chooseSeconds: 1.5f, dodgeLeadSeconds: 0.45f, alwaysTakeCombat: true);
    }
}
