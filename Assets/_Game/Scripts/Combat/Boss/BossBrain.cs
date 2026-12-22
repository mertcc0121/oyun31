using LastLantern.Combat.Enemies;
using UnityEngine;

namespace LastLantern.Combat.Boss
{
    /// <summary>Boss'un bu adımdaki kararları. Phase sıfırdan farklıysa bu adımda faz değişti.</summary>
    public struct BossIntent
    {
        /// <summary>Bu adımda atılan normal vuruş sayısı.</summary>
        public int Hits;

        /// <summary>Çamur dalgasının telegraph'ı başladı.</summary>
        public bool WaveStarted;

        /// <summary>Telegraph bitti, çamur dalgası vurdu.</summary>
        public bool WaveLanded;

        /// <summary>Faz 2'ye girildi: düşman çağır.</summary>
        public bool Summon;

        /// <summary>Yeni faz (1–3); değişmediyse 0.</summary>
        public int Phase;
    }

    /// <summary>
    /// Bataklık Bekçisi'nin davranışı: düzenli vuruş, telegraph'lı çamur dalgası, fazlar. Saf C#.
    /// Faz 1 (HP %100–60): dalga 6 sn'de bir. Faz 2 (%60–25): iki Sis Sülüğü çağırır, dalga 4 sn'de bir.
    /// Faz 3 (%25–0): öfke, normal vuruşlar 1,5 kat hızlanır. Kaynak: GDD bölüm 10.
    /// </summary>
    public sealed class BossBrain
    {
        private readonly BossConfig _config;
        private readonly EnemyState _state;

        private float _hitTimer;
        private float _waveTimer;
        private float _waveTelegraphRemaining;

        public BossBrain(BossConfig config, EnemyState state)
        {
            _config = config;
            _state = state;
            _hitTimer = config.hitInterval;
            _waveTimer = Mathf.Max(0f, config.waveIntervalPhase1 - config.waveTelegraphSeconds);
        }

        public int Phase { get; private set; } = 1;

        /// <summary>Faz 2'deki çağırma yapıldı mı (bir kez yapılır).</summary>
        public bool Summoned { get; private set; }

        public bool IsWaveTelegraphing => _waveTelegraphRemaining > 0f;
        public float WaveTelegraphRemaining => _waveTelegraphRemaining;

        public BossIntent Tick(float deltaTime)
        {
            var intent = new BossIntent();
            if (_state.IsDead || deltaTime <= 0f) return intent;

            UpdatePhase(ref intent);

            // Faz 3'te yalnızca normal vuruşlar hızlanır; dalga ritmi aynı kalır.
            _hitTimer -= deltaTime * (Phase == 3 ? _config.enrageMultiplier : 1f);
            while (_hitTimer <= 0f)
            {
                _hitTimer += _config.hitInterval;
                intent.Hits++;
            }

            if (_waveTelegraphRemaining > 0f)
            {
                _waveTelegraphRemaining = CombatTime.CountDown(_waveTelegraphRemaining, deltaTime);
                if (_waveTelegraphRemaining <= 0f) intent.WaveLanded = true;
                return intent;
            }

            _waveTimer = CombatTime.CountDown(_waveTimer, deltaTime);
            if (_waveTimer > 0f) return intent;

            // Sayaç telegraph'ın başlangıcına kadar işler; dalga telegraph bitince vurur.
            var interval = Phase == 1 ? _config.waveIntervalPhase1 : _config.waveIntervalPhase2;
            _waveTimer = Mathf.Max(0f, interval - _config.waveTelegraphSeconds);
            intent.WaveStarted = true;
            if (_config.waveTelegraphSeconds > 0f) _waveTelegraphRemaining = _config.waveTelegraphSeconds;
            else intent.WaveLanded = true;
            return intent;
        }

        private void UpdatePhase(ref BossIntent intent)
        {
            var fraction = _state.Health / _state.MaxHealth;
            var phase = fraction > _config.phase2Threshold ? 1 : fraction > _config.phase3Threshold ? 2 : 3;
            if (phase == Phase) return;

            Phase = phase;
            intent.Phase = phase;
            if (phase < 2 || Summoned) return;

            Summoned = true;
            intent.Summon = true;
        }
    }
}
