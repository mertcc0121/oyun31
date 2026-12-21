using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>
    /// İksir envanterini sahnede çalıştırır: sandıktan gelen iksirleri ekler, düğmeyle istenince kullanır.
    /// HP doluyken ya da kahraman ölmüşken iksir harcanmaz.
    /// </summary>
    public sealed class PotionBelt : MonoBehaviour
    {
        [SerializeField] private HealthConfig config;

        private PotionInventory _inventory;
        private float _current;
        private float _max;
        private bool _dead;

        private void Awake()
        {
            // Başlangıç iksiri ve maks HP sefer için hazırlanan ayar kopyasından (Erzak, Sağlam Beden).
            var run = RunLoadout.Current?.Health ?? config;
            _inventory = new PotionInventory(run.maxPotions, run.startingPotions);
            _max = run.maxHealth;
            _current = _max;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<PotionGained>(OnPotionGained);
            EventBus.Subscribe<PotionUseRequested>(OnUseRequested);
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PotionGained>(OnPotionGained);
            EventBus.Unsubscribe<PotionUseRequested>(OnUseRequested);
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Start()
        {
            Publish();
        }

        private void OnPotionGained(PotionGained evt)
        {
            if (_inventory.Add(evt.Amount) > 0) Publish();
        }

        private void OnUseRequested(PotionUseRequested evt)
        {
            if (_dead || _current >= _max || !_inventory.TryUse()) return;
            EventBus.Publish(new HeroHealRequested(PotionInventory.HealAmount(_max, config.potionHealFraction), false));
            Publish();
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            _current = evt.Current;
            _max = evt.Max;
        }

        private void OnHeroDied(HeroDied evt)
        {
            _dead = true;
        }

        private void Publish()
        {
            EventBus.Publish(new PotionsChanged(_inventory.Count, _inventory.Max));
        }
    }
}
