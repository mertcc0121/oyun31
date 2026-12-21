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

        /// <summary>Telegraph başladıktan kaç saniye sonra kaçınılır: vuruştan hemen önce, pencere vuruşu kapsasın.</summary>
        public readonly float DodgeLeadSeconds;

        public CareerBotProfile(float reactSeconds, float tapAccuracy, float dodgeChance, float chaseThiefChance,
            float chestSuccess, float veinTapsPerSecond, float veinAccuracy, float lowHealthForSafeRoom,
            float potionBelow, float chooseSeconds, float dodgeLeadSeconds)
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
        }

        public static readonly CareerBotProfile NewPlayer = new CareerBotProfile(
            reactSeconds: 0.25f, tapAccuracy: 0.90f, dodgeChance: 0.50f, chaseThiefChance: 0.50f,
            chestSuccess: 0.55f, veinTapsPerSecond: 3f, veinAccuracy: 0.85f, lowHealthForSafeRoom: 0.40f,
            potionBelow: 0.30f, chooseSeconds: 1.5f, dodgeLeadSeconds: 0.45f);
    }
}
