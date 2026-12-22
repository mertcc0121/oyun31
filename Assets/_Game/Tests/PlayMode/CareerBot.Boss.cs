using System.Collections;
using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>
    /// CareerBot'un kamp davranışı ve tam sefer raporunun sayaçları: Golem telegraph'ları ve kaçınmalar,
    /// Hırsız kovalamacası, kamp (HP), boss fazları, çamur dalgaları, çağırma ve fener daralması.
    /// Ölümsüz botta vuruşlar zaten hasar vermediği için kaçınma, vuruşun kaçınma penceresine denk
    /// gelip gelmediğinden ölçülür.
    /// </summary>
    public sealed partial class CareerBot
    {
        /// <summary>Kamp ekranını okuyup düğmeye basmadan önce beklenen süre (sn).</summary>
        private const float CampReadSeconds = 1.5f;

        private const string GolemKind = "enm_mud_golem";
        private const string ThiefKind = "enm_lantern_thief";

        private readonly Dictionary<int, string> _kinds = new Dictionary<int, string>();
        private float _dodgeUntil = -1f;
        private bool _waveJustReleased;
        private float _campAt = -1f;
        private float _campHealthHigh;
        private int _golemAttacks;
        private int _golemInWindow;
        private int _waveAttacks;
        private int _waveInWindow;

        /// <summary>Görülen Golem telegraph'ı, telegraph'ta yapılan kaydırma, gelen vuruş ve kaçınma penceresine denk gelen vuruş.</summary>
        public int GolemTelegraphs { get; private set; }
        public int GolemDodges { get; private set; }
        public int GolemAttacks => _golemAttacks;
        public int GolemHitsInDodgeWindow => _golemInWindow;

        /// <summary>Doğan Hırsız, gerçekleşen hırsızlık, başlatılan kovalamaca ve geri alınan gold.</summary>
        public int Thieves { get; private set; }
        public int Thefts { get; private set; }
        public int Chases { get; private set; }
        public int GoldRecovered { get; private set; }

        /// <summary>
        /// Kamp: odaya girildiğindeki HP (iyileştirmeden önce), kampta görülen en yüksek HP (iyileştirmeden sonra)
        /// ve en düşük HP (akma durduysa değişmez).
        /// </summary>
        public float CampHealthBefore { get; private set; }
        public float CampHealthHigh => _campHealthHigh;
        public float CampHealthLow { get; private set; }
        public float CampHealthFull { get; private set; }
        public float CampWaitSeconds { get; private set; }

        /// <summary>Boss: ulaşılan son faz, dalga sayısı, kaçınma penceresine denk gelen dalga, çağırılan düşman, fener daraldı mı.</summary>
        public int BossPhase { get; private set; }
        public int BossWaves { get; private set; }
        public int BossWavesInDodgeWindow => _waveInWindow;
        public int BossSummons { get; private set; }
        public bool LightNarrowed { get; private set; }

        private void SubscribeBoss()
        {
            EventBus.Subscribe<EnemySpawned>(OnKindSpawned);
            EventBus.Subscribe<HeroAttacked>(OnAttacked);
            EventBus.Subscribe<DodgeStarted>(OnDodgeStarted);
            EventBus.Subscribe<GoldReturnRequested>(OnGoldReturned);
            EventBus.Subscribe<BossPhaseChanged>(OnBossPhaseChanged);
            EventBus.Subscribe<BossWaveTelegraphStarted>(OnBossWaveTelegraph);
            EventBus.Subscribe<BossWaveReleased>(OnBossWaveReleased);
            EventBus.Subscribe<BossSummonRequested>(OnBossSummoned);
            EventBus.Subscribe<LanternScaleChanged>(OnLanternScaleChanged);
            EventBus.Subscribe<HeroHealthChanged>(OnCampHealthChanged);
        }

        private void UnsubscribeBoss()
        {
            EventBus.Unsubscribe<EnemySpawned>(OnKindSpawned);
            EventBus.Unsubscribe<HeroAttacked>(OnAttacked);
            EventBus.Unsubscribe<DodgeStarted>(OnDodgeStarted);
            EventBus.Unsubscribe<GoldReturnRequested>(OnGoldReturned);
            EventBus.Unsubscribe<BossPhaseChanged>(OnBossPhaseChanged);
            EventBus.Unsubscribe<BossWaveTelegraphStarted>(OnBossWaveTelegraph);
            EventBus.Unsubscribe<BossWaveReleased>(OnBossWaveReleased);
            EventBus.Unsubscribe<BossSummonRequested>(OnBossSummoned);
            EventBus.Unsubscribe<LanternScaleChanged>(OnLanternScaleChanged);
            EventBus.Unsubscribe<HeroHealthChanged>(OnCampHealthChanged);
        }

        /// <summary>Kamp: ekranı okur, sonra "Boss'a hazırım" düğmesine basar.</summary>
        private IEnumerator ReadyForBoss()
        {
            if (Time.time < _campAt + CampReadSeconds) yield break;
            var button = BotInput.Find("Canvas/CampPanel/ReadyButton");
            if (button == null) yield break;
            CampWaitSeconds = Time.time - _campAt;
            yield return BotInput.Tap(BotInput.TapPoint(button));
        }

        /// <summary>Kampa girildi (CareerBot.OnRoomEntered çağırır; odanın iyileştirmesinden önce çalışır).</summary>
        private void EnterCamp()
        {
            _campAt = Time.time;
            CampHealthBefore = _health;
            CampHealthLow = _health;
            _campHealthHigh = _health;
            CampHealthFull = _maxHealth;
        }

        private void OnKindSpawned(EnemySpawned evt)
        {
            // Düşman küplerinin adı dosya adıyla başlar (RoomDirector): enm_mud_golem_12.
            var name = evt.Transform != null ? evt.Transform.name : string.Empty;
            var kind = name.StartsWith("enm_") ? name.Substring(0, name.LastIndexOf('_')) : string.Empty;
            _kinds[evt.Id] = kind;
            if (kind == ThiefKind) Thieves++;
        }

        /// <summary>Telegraph'ı yapan küp Golem mi (CareerBot.Combat'taki kaçınma sayacı için)?</summary>
        private static bool IsGolem(GameObject go)
        {
            return go != null && go.name.StartsWith(GolemKind);
        }

        private void OnAttacked(HeroAttacked evt)
        {
            if (evt.SourceId == BossEnemy.Id)
            {
                // Dalga, BossWaveReleased'dan hemen sonra HeroAttacked olarak gelir.
                if (_waveJustReleased)
                {
                    _waveJustReleased = false;
                    _waveAttacks++;
                    if (Time.time < _dodgeUntil) _waveInWindow++;
                }
                return;
            }

            if (!_kinds.TryGetValue(evt.SourceId, out var kind) || kind != GolemKind) return;
            _golemAttacks++;
            if (Time.time < _dodgeUntil) _golemInWindow++;
        }

        private void OnDodgeStarted(DodgeStarted evt)
        {
            _dodgeUntil = Time.time + evt.Duration;
        }

        private void OnGoldReturned(GoldReturnRequested evt)
        {
            GoldRecovered += evt.Amount;
        }

        private void OnBossPhaseChanged(BossPhaseChanged evt)
        {
            if (evt.Phase > BossPhase) BossPhase = evt.Phase;
        }

        private void OnBossWaveTelegraph(BossWaveTelegraphStarted evt)
        {
            BossWaves++;
        }

        private void OnBossWaveReleased(BossWaveReleased evt)
        {
            _waveJustReleased = true;
        }

        private void OnBossSummoned(BossSummonRequested evt)
        {
            BossSummons += evt.Count;
        }

        private void OnLanternScaleChanged(LanternScaleChanged evt)
        {
            if (evt.Scale < 1f) LightNarrowed = true;
        }

        private void OnCampHealthChanged(HeroHealthChanged evt)
        {
            if (Phase != BotPhase.Camp) return;
            if (evt.Current < CampHealthLow) CampHealthLow = evt.Current;
            if (evt.Current > _campHealthHigh) _campHealthHigh = evt.Current;
            CampHealthFull = evt.Max;
        }

        /// <summary>Tam seferin raporu: mekaniklerin çalıştığını gösteren sayılar.</summary>
        public string FullRunReport()
        {
            return "Golem telegraph'ı: " + GolemTelegraphs + " görüldü, " + GolemDodges + " kaydırma; "
                   + GolemHitsInDodgeWindow + "/" + GolemAttacks + " vuruş kaçınma penceresine denk geldi\n"
                   + "Hırsız: " + Thieves + " doğdu, " + Thefts + " hırsızlık, " + Chases + " kovalamaca, "
                   + GoldRecovered + " gold geri alındı\n"
                   + "Kamp: HP " + CampHealthBefore.ToString("0") + " → " + CampHealthHigh.ToString("0") + "/"
                   + CampHealthFull.ToString("0") + "; beklerken en düşük HP " + CampHealthLow.ToString("0.0")
                   + " (" + CampWaitSeconds.ToString("0.0") + " sn)\n"
                   + "Boss: faz " + BossPhase + ", " + BossWaves + " dalga (" + BossWavesInDodgeWindow
                   + " kaydırma penceresinde), " + BossSummons + " Sülük çağırdı; fener daraldı mı: "
                   + (LightNarrowed ? "evet" : "hayır");
        }
    }
}
