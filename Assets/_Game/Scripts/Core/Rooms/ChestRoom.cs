using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Core.Rooms
{
    /// <summary>
    /// Sandık odası: tek denemelik zamanlama mini oyunu. İbre gidip gelir; ekrana dokununca durur.
    /// Yeşil bölge ödülü verir, ortadaki mükemmel bölge katlar, ıska payını verir. Ödül olayla gönderilir.
    /// Yeşil bölge genişliği sefer için hazırlanan ayar kopyasından gelir (Sandık Gözü düğümü).
    /// </summary>
    public sealed class ChestRoom : MonoBehaviour
    {
        [SerializeField] private ChestConfig config;
        [SerializeField] private Transform hero;
        [SerializeField] private Material chestMaterial;
        [SerializeField] private Material openMaterial;

        private ChestConfig _run;
        private ChestPlan _plan;
        private GameObject _chest;
        private int _turn;
        private float _elapsed;
        private float _resultRemaining;
        private bool _playing;
        private bool _showingResult;

        private void Awake()
        {
            _run = RunLoadout.Current?.Chest ?? config;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<ScreenTapped>(OnScreenTapped);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<ScreenTapped>(OnScreenTapped);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (_playing)
            {
                _elapsed += Time.deltaTime;
                EventBus.Publish(new ChestNeedleMoved(ChestModel.Needle(_elapsed, config.needlePeriod)));
                return;
            }

            if (!_showingResult) return;
            _resultRemaining -= Time.deltaTime;
            if (_resultRemaining > 0f) return;
            _showingResult = false;
            Clear();
            EventBus.Publish(new RoomCompleted(_turn));
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (evt.Kind != RoomKind.Chest || _playing || _showingResult) return;

            _turn = evt.Turn;
            _plan = ChestModel.Plan(_run, evt.RunSeed, evt.Turn, evt.Slot);
            _elapsed = 0f;
            _playing = true;
            Build();
            EventBus.Publish(new ChestStarted(_plan.ZoneCenter, _run.greenWidth, _run.perfectWidth));
            EventBus.Publish(new ChestNeedleMoved(0f));
        }

        private void Build()
        {
            _chest = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _chest.name = "env_chest";
            _chest.transform.SetParent(transform, false);
            var position = hero.position + Vector3.forward * config.chestDistance;
            position.y = config.chestSize.y * 0.5f;
            _chest.transform.position = position;
            _chest.transform.localScale = config.chestSize;
            _chest.GetComponent<Renderer>().sharedMaterial = chestMaterial;
            Destroy(_chest.GetComponent<BoxCollider>());
        }

        private void OnScreenTapped(ScreenTapped evt)
        {
            if (!_playing) return;
            Resolve(ChestModel.Needle(_elapsed, config.needlePeriod));
        }

        private void Resolve(float needle)
        {
            _playing = false;
            var result = ChestModel.Judge(needle, _plan.ZoneCenter, _run.greenWidth, _run.perfectWidth);
            var amount = ChestModel.Reward(config, _plan.Kind, result, _turn);
            Grant(_plan.Kind, amount);
            if (result != ChestResult.Miss && _chest != null)
            {
                _chest.GetComponent<Renderer>().sharedMaterial = openMaterial;
            }

            EventBus.Publish(new ChestResolved(result, _plan.Kind, amount));
            _resultRemaining = config.resultSeconds;
            _showingResult = true;
        }

        private static void Grant(ChestRewardKind kind, int amount)
        {
            if (amount <= 0) return;
            switch (kind)
            {
                case ChestRewardKind.Gold:
                    EventBus.Publish(new GoldGained(amount));
                    break;
                case ChestRewardKind.Ore:
                    EventBus.Publish(new OreGained(amount));
                    break;
                default:
                    EventBus.Publish(new PotionGained(amount));
                    break;
            }
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            if (_playing) Resolve(_plan.ZoneCenter);
        }

        private void OnHeroDied(HeroDied evt)
        {
            _playing = false;
            _showingResult = false;
        }

        private void Clear()
        {
            if (_chest != null) Destroy(_chest);
            _chest = null;
        }
    }
}
