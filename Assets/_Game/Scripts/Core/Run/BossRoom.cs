using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Events;
using LastLantern.UI;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Boss odası (30. tur): Bataklık Bekçisi'ni kahramanın karşısına koyar. Boss ölünce sonuç yazını
    /// gösterir, kalan düşmanları öldürür ve odayı bitirir; son tur olduğu için sefer zaferle biter.
    /// Davranış BossBrain'dedir; ödülü RunWallet işler.
    /// </summary>
    public sealed class BossRoom : MonoBehaviour
    {
        [SerializeField] private BossConfig config;
        [SerializeField] private Transform hero;
        [SerializeField] private Material bossMaterial;
        [SerializeField] private FeedbackConfig feedback;

        private int _turn;
        private float _resultRemaining;
        private bool _fighting;
        private bool _showingResult;

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<BossDefeated>(OnBossDefeated);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<BossDefeated>(OnBossDefeated);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        /// <summary>Sonuç yazının süresini işler; süre dolunca odayı bitirir.</summary>
        internal void Tick(float deltaTime)
        {
            if (!_showingResult) return;
            _resultRemaining -= deltaTime;
            if (_resultRemaining > 0f) return;

            _showingResult = false;
            EventBus.Publish(new RoomCompleted(_turn));
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (evt.Kind != RoomKind.Boss || _fighting || _showingResult) return;

            _turn = evt.Turn;
            _fighting = true;

            var boss = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boss.name = "enm_bog_warden";
            boss.transform.SetParent(transform, false);
            boss.transform.localScale = config.size;
            boss.transform.position = new Vector3(0f, config.size.y * 0.5f, hero.position.z + config.distance);
            boss.GetComponent<Renderer>().sharedMaterial = bossMaterial;
            // Dokunma ışını bu collider'a çarpar. BoxCollider tipi kodda geçmeli ki
            // release build'deki "Strip Engine Code" onu atmasın.
            boss.GetComponent<BoxCollider>().isTrigger = true;
            boss.AddComponent<EnemyFlash>();
            boss.AddComponent<BossEnemy>().Init(config, evt.Turn, feedback);
        }

        internal void OnBossDefeated(BossDefeated evt)
        {
            if (!_fighting) return;
            _fighting = false;

            // Boss yenilince çağırdığı düşmanlar da can verir: savaş biter.
            EventBus.Publish(new KillAllEnemiesRequested());
            EventBus.Publish(new BannerRequested(config.displayName + " yenildi", config.resultSeconds));
            _resultRemaining = config.resultSeconds;
            _showingResult = true;
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            // Boss ödülsüz çıkarıldı (BossEnemy de bu olayı dinler); oda hemen biter.
            if (!_fighting) return;
            _fighting = false;
            EventBus.Publish(new RoomCompleted(_turn));
        }

        private void OnHeroDied(HeroDied evt)
        {
            _fighting = false;
            _showingResult = false;
        }
    }
}
