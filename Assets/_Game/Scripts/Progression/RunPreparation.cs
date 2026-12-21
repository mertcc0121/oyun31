using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>
    /// Run sahnesi açılırken seferi hazırlar: kaydı okur ve RunLoadout.Current'i kurar.
    /// Yürütme sırası en öndedir; diğer sistemler kendi Awake'inde hazır bulur.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class RunPreparation : MonoBehaviour
    {
        [SerializeField] private HeroCombatConfig combat;
        [SerializeField] private HealthConfig health;
        [SerializeField] private MineConfig mine;
        [SerializeField] private ChestConfig chest;
        [SerializeField] private SkillTreeConfig tree;
        [SerializeField] private EquipmentConfig equipment;

        private RunLoadout _built;

        private void Awake()
        {
            if (RunLoadout.Current != null) return;   // Testler kendi hazırladı ya da sahne yeniden yüklendi.

            var save = SaveService.Load(SaveService.ActivePath);
            _built = RunLoadout.Build(combat, health, mine, chest, tree, equipment, save);
            RunLoadout.Current = _built;
        }

        private void OnDestroy()
        {
            if (_built == null) return;
            if (RunLoadout.Current == _built) RunLoadout.Current = null;
            _built.Release();
            _built = null;
        }
    }
}
