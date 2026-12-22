using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using LastLantern.UI;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Savaş odasını yürütür: planı seed'den üretir, düşmanları sırayla ve tura göre güçlendirilmiş
    /// doğurur, hepsi gidince RoomCompleted yayınlar. Boss'un faz 2'de çağırdığı düşmanları da doğurur.
    /// </summary>
    public sealed class RoomDirector : MonoBehaviour
    {
        [SerializeField] private CombatScalingConfig scaling;
        [SerializeField] private Transform hero;
        [SerializeField] private Material enemyMaterial;
        [SerializeField] private FeedbackConfig feedback;

        private readonly HashSet<int> _alive = new HashSet<int>();
        private readonly List<SpawnEntry> _summons = new List<SpawnEntry>();
        private RoomPlan _plan;
        private int _turn;
        private int _nextSpawn;
        private int _nextSummon;
        private float _elapsed;
        private float _heroZ;
        private int _nextEnemyId;
        private bool _inCombat;
        private bool _summoning;
        private bool _stopped;

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Subscribe<BossSummonRequested>(OnBossSummonRequested);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Unsubscribe<BossSummonRequested>(OnBossSummonRequested);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (_stopped || (!_inCombat && !_summoning)) return;

            _elapsed += Time.deltaTime;
            if (_inCombat)
            {
                var spawns = _plan.Spawns;
                while (_nextSpawn < spawns.Count && spawns[_nextSpawn].Time <= _elapsed)
                {
                    Spawn(spawns[_nextSpawn]);
                    _nextSpawn++;
                }

                if (_nextSpawn >= spawns.Count && _alive.Count == 0) FinishRoom();
            }

            if (!_summoning) return;
            while (_nextSummon < _summons.Count && _summons[_nextSummon].Time <= _elapsed)
            {
                Spawn(_summons[_nextSummon]);
                _nextSummon++;
            }
            if (_nextSummon >= _summons.Count) _summoning = false;
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (_stopped || _inCombat || _summoning || evt.Kind != RoomKind.Combat) return;

            _turn = evt.Turn;
            _plan = RoomSpawnPlanner.Plan(scaling, evt.RunSeed, evt.Turn, evt.Slot);
            _heroZ = hero.position.z;
            _nextSpawn = 0;
            _elapsed = 0f;
            _inCombat = true;
        }

        private void OnBossSummonRequested(BossSummonRequested evt)
        {
            if (_stopped || _inCombat || _summoning || evt.Enemy == null || evt.Count <= 0) return;

            _turn = evt.Turn;
            _heroZ = hero.position.z;
            _elapsed = 0f;
            _summons.Clear();
            _nextSummon = 0;
            _summoning = true;

            // Çağırılanlar koridorun iki yanında dönüşümlü doğar.
            for (var i = 0; i < evt.Count; i++)
            {
                var lane = Mathf.Lerp(-scaling.laneHalfWidth, scaling.laneHalfWidth, i % 2 == 0 ? 0.3f : 0.7f);
                _summons.Add(new SpawnEntry(evt.Enemy, i * evt.Spacing, lane));
            }
        }

        private void Spawn(SpawnEntry entry)
        {
            var config = entry.Enemy;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"{config.name}_{_nextEnemyId}";
            go.transform.SetParent(transform, false);
            go.transform.localScale = config.size;
            go.transform.position = new Vector3(entry.Lane, config.size.y * 0.5f, _heroZ + scaling.spawnDistance);
            go.GetComponent<Renderer>().sharedMaterial = enemyMaterial;
            // Dokunma ışını bu collider'a çarpar. BoxCollider tipi kodda geçmeli ki
            // release build'deki "Strip Engine Code" onu atmasın.
            go.GetComponent<BoxCollider>().isTrigger = true;
            go.AddComponent<EnemyFlash>();

            var id = _nextEnemyId++;
            _alive.Add(id);
            go.AddComponent<Enemy>().Init(id, config, StatsFor(scaling, config, _turn), _heroZ, feedback);
        }

        /// <summary>Düşmanın tura göre değerleri. Gold'a Altın Avcısı burada uygulanır; RunWallet yeniden çarpmaz.</summary>
        internal static EnemyStats StatsFor(CombatScalingConfig scaling, EnemyConfig config, int turn)
        {
            var goldMultiplier = RunLoadout.Current?.Stats.GoldMultiplier ?? 1f;
            return new EnemyStats(
                config.maxHealth * CombatScaling.HealthMultiplier(scaling, turn),
                config.DamagePerHit * CombatScaling.DamageMultiplier(scaling, turn),
                CombatScaling.Gold(scaling, config.gold, turn, goldMultiplier));
        }

        private void OnEnemyRemoved(EnemyRemoved evt)
        {
            _alive.Remove(evt.Id);
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            if (!_inCombat) return;
            // Düşmanlar SkipRoomRequested'ı kendileri dinleyip çıkar; kalan doğmalar iptal.
            _nextSpawn = _plan.Spawns.Count;
            FinishRoom();
        }

        private void FinishRoom()
        {
            _inCombat = false;
            _alive.Clear();
            EventBus.Publish(new RoomCompleted(_turn));
        }

        private void OnHeroDied(HeroDied evt)
        {
            _stopped = true;
        }
    }
}
