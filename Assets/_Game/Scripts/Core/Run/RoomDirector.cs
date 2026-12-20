using System.Collections.Generic;
using LastLantern.Combat.Enemies;
using LastLantern.Events;
using LastLantern.UI;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Savaş odasına girilince planı uygular: düşmanları sırayla doğurur,
    /// hepsi gidince RoomCleared yayınlar.
    /// </summary>
    public sealed class RoomDirector : MonoBehaviour
    {
        [SerializeField] private RunLayoutConfig layout;
        [SerializeField] private Material enemyMaterial;
        [SerializeField] private FeedbackConfig feedback;

        private readonly HashSet<int> _alive = new HashSet<int>();
        private List<SpawnEntry> _plan;
        private int _roomIndex = -1;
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
            EventBus.Subscribe<OilDepleted>(OnOilDepleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<OilDepleted>(OnOilDepleted);
        }

        private void Update()
        {
            if (!_inCombat || _stopped) return;

            _elapsed += Time.deltaTime;
            while (_nextSpawn < _plan.Count && _plan[_nextSpawn].Time <= _elapsed)
            {
                Spawn(_plan[_nextSpawn]);
                _nextSpawn++;
            }

            if (_nextSpawn >= _plan.Count && _alive.Count == 0) FinishRoom();
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (_stopped || _inCombat) return;

            var room = layout.RoomAt(evt.Index);
            if (room == null || room.type != RoomType.Combat) return;

            _plan = RoomSpawnPlanner.Plan(room, layout.seed, evt.Index);
            if (_plan.Count == 0) return;

            _roomIndex = evt.Index;
            _heroZ = evt.HeroZ;
            _nextSpawn = 0;
            _elapsed = 0f;
            _inCombat = true;
            EventBus.Publish(new CombatStarted(evt.Index));
        }

        private void Spawn(SpawnEntry entry)
        {
            var config = entry.Enemy;
            var room = layout.RoomAt(_roomIndex);
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"{config.name}_{_nextEnemyId}";
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            go.transform.localScale = config.size;
            go.transform.position = new Vector3(entry.Lane, config.size.y * 0.5f, _heroZ + room.spawnDistance);
            go.GetComponent<Renderer>().sharedMaterial = enemyMaterial;
            go.AddComponent<EnemyFlash>();

            var id = _nextEnemyId++;
            _alive.Add(id);
            go.AddComponent<Enemy>().Init(id, config, _heroZ, feedback);
        }

        private void OnEnemyRemoved(EnemyRemoved evt)
        {
            _alive.Remove(evt.Id);
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            if (!_inCombat) return;
            // Düşmanlar SkipRoomRequested'ı kendileri dinleyip çıkar; kalan doğmalar iptal.
            _nextSpawn = _plan.Count;
            FinishRoom();
        }

        private void FinishRoom()
        {
            _inCombat = false;
            _alive.Clear();
            EventBus.Publish(new RoomCleared(_roomIndex));
        }

        private void OnOilDepleted(OilDepleted evt)
        {
            _stopped = true;
        }
    }
}
