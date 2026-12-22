using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>
    /// Yürüme sallanmasının saf hesabı. El yatayda adım başına yarım, dikeyde tam salınım yapar: sekiz çizer.
    /// Ağırlık yürürken 1'e, dururken 0'a yumuşakça gider; dururken yerini nefes alma alır.
    /// </summary>
    public sealed class WalkFeelModel
    {
        private readonly WalkFeelConfig _config;
        private float _phase;
        private float _breath;

        public WalkFeelModel(WalkFeelConfig config)
        {
            _config = config;
        }

        public bool Walking { get; set; }

        /// <summary>Sallanmanın ağırlığı (0–1).</summary>
        public float Weight { get; private set; }

        /// <summary>Elin yer değişimi (ekran yüksekliğinin oranı).</summary>
        public Vector2 Hand { get; private set; }

        /// <summary>Ekranın dikey oynaması (ekran yüksekliğinin oranı).</summary>
        public float Screen { get; private set; }

        /// <summary>Fener ışığının yarıçap çarpanı.</summary>
        public float Light { get; private set; } = 1f;

        public void Tick(float deltaTime)
        {
            Weight = Mathf.MoveTowards(Weight, Walking ? 1f : 0f, deltaTime / _config.settleSeconds);
            _phase = Weight > 0f ? _phase + deltaTime * _config.stepsPerSecond * Mathf.PI : 0f;
            _breath += deltaTime * 2f * Mathf.PI / _config.breatheSeconds;

            var weight = Mathf.SmoothStep(0f, 1f, Weight);
            var step = Mathf.Sin(_phase * 2f);
            var breath = Mathf.Sin(_breath) * _config.breatheHeight * (1f - weight);
            Hand = new Vector2(Mathf.Sin(_phase) * _config.handBob.x * weight, step * _config.handBob.y * weight + breath);
            Screen = step * _config.screenBob * weight;
            Light = 1f + step * _config.lightFlicker * weight;
        }
    }
}
