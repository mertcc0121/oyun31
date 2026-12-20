using System.Collections.Generic;
using LastLantern.Combat.Enemies;
using LastLantern.Events;
using LastLantern.UI;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Savaş odasını yürütür: planı seed'den üretir, düşmanları sırayla ve tura göre güçlendirilmiş
    /// doğurur, hepsi gidince RoomCompleted yayınlar.
    /// </summary>
    public sealed class RoomDirector : MonoBehaviour
    {
        [SerializeField] private CombatScalingConfig scaling;
        [SerializeField] private Transform hero;
        [SerializeField] private Material enemyMaterial;
        [SerializeField] private FeedbackConfig feedback;

        private readonly HashSet<int> _alive = new HashSet<int>();
        private RoomPlan _plan;
        private int _turn;
        private int _nextSpawn;
        private float _elapsed;
        private float _heroZ;
        private int _nextEnemyId;
        private bool _inCombat;
        private bool _stopped;

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (!_inCombat || _stopped) return;

            _elapsed += Time.deltaTime;
            var spawns = _plan.Spawns;
            while (_nextSpawn < spawns.Count && spawns[_nextSpawn].Time <= _elapsed)
            {
                Spawn(spawns[_nextSpawn]);
                _nextSpawn++;
            }

            if (_nextSpawn >= spawns.Count && _alive.Count == 0) FinishRoom();
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (_stopped || _inCombat || evt.Kind != RoomKind.Combat) return;

            _turn = evt.Turn;
            _plan = RoomSpawnPlanner.Plan(scaling, evt.RunSeed, evt.Turn, evt.Slot);
            _heroZ = hero.position.z;
            _nextSpawn = 0;
            _elapsed = 0f;
            _inCombat = true;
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
            var stats = new EnemyStats(
                config.maxHealth * CombatScaling.HealthMultiplier(scaling, _turn),
                config.DamagePerHit * CombatScaling.DamageMultiplier(scaling, _turn),
                CombatScaling.Gold(scaling, config.gold, _turn));
            go.AddComponent<Enemy>().Init(id, config, stats, _heroZ, feedback);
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
