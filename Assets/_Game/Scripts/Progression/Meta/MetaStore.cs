using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Köz sahnesindeki kalıcı ilerleme sahibi: kaydı açılışta okur, satın alma ve sıfırlama isteklerini uygular,
    /// her değişimde diske yazar ve MetaChanged yayınlar. Run sahnesinde bankayı RunWallet günceller.
    /// </summary>
    public sealed class MetaStore : MonoBehaviour
    {
        [SerializeField] private SkillTreeConfig tree;
        [SerializeField] private EquipmentConfig equipment;

        private MetaProgress _meta;

        public MetaProgress Meta => _meta;

        private void Awake()
        {
            Reload();
        }

        private void Start()
        {
            // Ekranlar OnEnable'de abone olur; ilk görüntü herkes hazırken yayınlanır.
            Publish();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<TreeUpgradeRequested>(OnTreeUpgradeRequested);
            EventBus.Subscribe<EquipmentUpgradeRequested>(OnEquipmentUpgradeRequested);
            EventBus.Subscribe<SaveResetRequested>(OnSaveResetRequested);
            EventBus.Subscribe<DebugGoldRequested>(OnDebugGoldRequested);
            EventBus.Subscribe<DebugOreRequested>(OnDebugOreRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TreeUpgradeRequested>(OnTreeUpgradeRequested);
            EventBus.Unsubscribe<EquipmentUpgradeRequested>(OnEquipmentUpgradeRequested);
            EventBus.Unsubscribe<SaveResetRequested>(OnSaveResetRequested);
            EventBus.Unsubscribe<DebugGoldRequested>(OnDebugGoldRequested);
            EventBus.Unsubscribe<DebugOreRequested>(OnDebugOreRequested);
        }

        /// <summary>Kaydı diskten yeniden okur (test ve debug için de kullanılır).</summary>
        public void Reload()
        {
            _meta = new MetaProgress(tree, equipment, SaveService.Load(SaveService.ActivePath));
        }

        private void Commit()
        {
            SaveService.Save(SaveService.ActivePath, _meta.Data);
            Publish();
        }

        private void Publish()
        {
            EventBus.Publish(new MetaChanged(_meta.Data));
        }

        private void OnTreeUpgradeRequested(TreeUpgradeRequested evt)
        {
            if (_meta.TryBuy(evt.NodeId)) Commit();
        }

        private void OnEquipmentUpgradeRequested(EquipmentUpgradeRequested evt)
        {
            if (_meta.TryBuy(evt.Kind)) Commit();
        }

        private void OnSaveResetRequested(SaveResetRequested evt)
        {
            _meta = new MetaProgress(tree, equipment, SaveData.Fresh());
            Commit();
        }

        private void OnDebugGoldRequested(DebugGoldRequested evt)
        {
            _meta.AddGold(evt.Amount);
            Commit();
        }

        private void OnDebugOreRequested(DebugOreRequested evt)
        {
            _meta.AddOre(evt.Amount);
            Commit();
        }
    }
}
