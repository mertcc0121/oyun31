using Unity.Scripting.LifecycleManagement;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Simüle edilen oyuncu. Değerler Python denge modelindeki profillerdir (tools/sim/params.py PLAYERS);
    /// oyun verisi değil, oyuncu modelidir.
    /// </summary>
    [NoAutoStaticsCleanup]
    internal readonly struct BalancePlayer
    {
        /// <summary>Python modelindeki profil adı.</summary>
        public readonly string Name;

        /// <summary>Tık bekleme süresi bitince dokunmaya kadar geçen süre (sn).</summary>
        public readonly float ReactSeconds;
        public readonly float TapAccuracy;

        /// <summary>Telegraph'lı saldırıda (Golem, boss dalgası) kaçınma olasılığı.</summary>
        public readonly float DodgeChance;
        public readonly float ChaseThiefChance;

        /// <summary>Sandık becerisi: ×0,55 yeşil bölgeyi tutturma, ×0,12 mükemmel olasılığı.</summary>
        public readonly float ChestSkill;
        public readonly float VeinTapsPerSecond;
        public readonly float VeinAccuracy;

        /// <summary>HP bu oranın altındayken güvenli oda (sandık, maden) seçer.</summary>
        public readonly float LowHealthFraction;

        private BalancePlayer(string name, float reactSeconds, float tapAccuracy, float dodgeChance, float chaseThiefChance,
            float chestSkill, float veinTapsPerSecond, float veinAccuracy, float lowHealthFraction)
        {
            Name = name;
            ReactSeconds = reactSeconds;
            TapAccuracy = tapAccuracy;
            DodgeChance = dodgeChance;
            ChaseThiefChance = chaseThiefChance;
            ChestSkill = chestSkill;
            VeinTapsPerSecond = veinTapsPerSecond;
            VeinAccuracy = veinAccuracy;
            LowHealthFraction = lowHealthFraction;
        }

        public static readonly BalancePlayer New = new BalancePlayer("yeni", 0.25f, 0.90f, 0.50f, 0.50f, 1.0f, 3f, 0.85f, 0.40f);
        public static readonly BalancePlayer Skilled = new BalancePlayer("becerikli", 0.05f, 0.97f, 0.90f, 0.90f, 1.4f, 5f, 0.95f, 0.50f);

        /// <summary>Kart karar süresi (sn). Python: choose_time.</summary>
        public const float ChooseSeconds = 1.5f;

        /// <summary>Python modelinin sandıkta geçirilen süre varsayımı (sn): chest_time. Yalnızca PythonModel kipinde.</summary>
        public const float PythonChestSeconds = 4.0f;

        /// <summary>Kampta geçen süre (sn); akma durur. Python: camp_time.</summary>
        public const float CampSeconds = 5.0f;
    }
}
