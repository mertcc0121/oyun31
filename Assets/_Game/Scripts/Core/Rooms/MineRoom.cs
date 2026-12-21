using System.Collections.Generic;
using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Core.Rooms
{
    /// <summary>
    /// Maden odası: kahramanın önüne bir kaya ve seed'li yerleşimle parlayan damarlar koyar. Yalnızca damara
    /// dokunmak kazar; kırılan damar ore verir. Süre dolunca ya da damarlar bitince oda biter.
    /// </summary>
    public sealed class MineRoom : MonoBehaviour
    {
        [SerializeField] private MineConfig config;
        [SerializeField] private Transform hero;
        [SerializeField] private Material rockMaterial;
        [SerializeField] private Material veinMaterial;

        private readonly List<MineVein> _veins = new List<MineVein>();
        private MineModel _model;
        private GameObject _rock;
        private int _turn;
        private float _remaining;
        private float _resultRemaining;
        private bool _mining;
        private bool _showingResult;

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<VeinTapRequested>(OnVeinTapped);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<VeinTapRequested>(OnVeinTapped);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (_mining)
            {
                _remaining = Mathf.Max(0f, _remaining - Time.deltaTime);
                EventBus.Publish(new RoomTimerChanged(_remaining, config.durationSeconds));
                if (_remaining <= 0f) StopMining();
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
            if (evt.Kind != RoomKind.Mine || _mining || _showingResult) return;

            _turn = evt.Turn;
            var plan = MineModel.Plan(config, evt.RunSeed, evt.Turn, evt.Slot);
            // Kazma gücü: taban + Kazma Ustası düğümü.
            var pickPower = RunLoadout.Current?.Stats.PickPower ?? config.pickPower;
            _model = new MineModel(plan.Cells.Count, config.veinDurability, pickPower,
                MineModel.OreFor(config, evt.Turn));
            Build(plan);
            _remaining = config.durationSeconds;
            _mining = true;
            EventBus.Publish(new BannerRequested("Maden\nParlayan damarlara dokun", 1.2f));
        }

        private void Build(MinePlan plan)
        {
            var center = hero.position + Vector3.forward * config.rockDistance;
            center.y = config.rockSize.y * 0.5f;
            _rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _rock.name = "env_mine_rock";
            _rock.transform.SetParent(transform, false);
            _rock.transform.position = center;
            _rock.transform.localScale = config.rockSize;
            _rock.GetComponent<Renderer>().sharedMaterial = rockMaterial;
            // Kayanın kendisine dokunmak bir şey yapmasın: ışın yalnızca damarlara çarpsın.
            Destroy(_rock.GetComponent<BoxCollider>());

            var columns = Mathf.Max(1, config.veinGrid.x);
            var rows = Mathf.Max(1, config.veinGrid.y);
            var face = center.z - config.rockSize.z * 0.5f - config.veinSize * 0.25f;
            for (var i = 0; i < plan.Cells.Count; i++)
            {
                var cell = plan.Cells[i];
                var x = Mathf.Lerp(-0.5f, 0.5f, (cell.x + 0.5f) / columns) * config.rockSize.x * 0.8f;
                var y = Mathf.Lerp(-0.5f, 0.5f, (cell.y + 0.5f) / rows) * config.rockSize.y * 0.8f;
                var vein = GameObject.CreatePrimitive(PrimitiveType.Cube);
                vein.name = $"env_mine_vein_{i}";
                vein.transform.SetParent(transform, false);
                vein.transform.position = new Vector3(center.x + x, center.y + y, face);
                vein.transform.localScale = new Vector3(config.veinSize, config.veinSize, config.veinSize * 0.5f);
                vein.GetComponent<Renderer>().sharedMaterial = veinMaterial;
                vein.GetComponent<BoxCollider>().isTrigger = true;
                var component = vein.AddComponent<MineVein>();
                component.Init(i);
                _veins.Add(component);
            }
        }

        private void OnVeinTapped(VeinTapRequested evt)
        {
            if (!_mining || _model == null) return;
            var ore = _model.Hit(evt.Index);
            var vein = evt.Index >= 0 && evt.Index < _veins.Count ? _veins[evt.Index] : null;
            if (vein != null)
            {
                if (_model.IsBroken(evt.Index)) vein.gameObject.SetActive(false);
                else vein.ShowDurability(_model.Durability(evt.Index) / config.veinDurability);
            }

            if (ore > 0) EventBus.Publish(new OreGained(ore));
            if (_model.AllBroken) StopMining();
        }

        private void StopMining()
        {
            _mining = false;
            EventBus.Publish(new RoomTimerChanged(0f, config.durationSeconds));
            var text = _model.OreMined > 0 ? $"+{_model.OreMined} ore" : "Ore çıkmadı";
            EventBus.Publish(new BannerRequested(text, config.resultSeconds));
            _resultRemaining = config.resultSeconds;
            _showingResult = true;
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            if (_mining) StopMining();
        }

        private void OnHeroDied(HeroDied evt)
        {
            _mining = false;
            _showingResult = false;
            EventBus.Publish(new RoomTimerChanged(0f, config.durationSeconds));
        }

        private void Clear()
        {
            foreach (var vein in _veins)
            {
                if (vein != null) Destroy(vein.gameObject);
            }
            _veins.Clear();
            if (_rock != null) Destroy(_rock);
            _rock = null;
        }
    }
}
