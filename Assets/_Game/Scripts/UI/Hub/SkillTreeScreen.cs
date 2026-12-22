using System.Collections.Generic;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using LastLantern.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    public enum NodeState
    {
        Buyable,
        TooExpensive,
        Locked,
        Maxed
    }

    /// <summary>
    /// Kandil Ağacı ekranı: her dal bir sütun, her düğüm bir düğme. Düğme adını, etkisini, seviyeyi ve
    /// durumunu gösterir: alınabilirse fiyatı, yoksa "Kilitli" (gereksinimle) ya da "Maks".
    /// Yalnızca alınabilir düğümlere basılır. Düğmeler ağaç ayarından çalışırken üretilir.
    /// </summary>
    public sealed class SkillTreeScreen : MonoBehaviour
    {
        [SerializeField] private SkillTreeConfig tree;
        [SerializeField] private EquipmentConfig equipment;

        [Tooltip("Sütunlar dal sırasına göre: Savaş, Dayanıklılık, Zenginlik.")]
        [SerializeField] private RectTransform[] branchColumns;

        [Tooltip("Devre dışı şablon; her düğüm için bir kopyası yapılır.")]
        [SerializeField] private Button nodeTemplate;

        [SerializeField] private TMP_Text summaryLabel;
        [SerializeField] private IconSet iconSet;

        [Header("Durum renkleri")]
        [SerializeField] private Color buyableColor = Color.white;
        [SerializeField] private Color tooExpensiveColor = new Color(0.6f, 0.6f, 0.6f, 1f);
        [SerializeField] private Color lockedColor = new Color(0.45f, 0.45f, 0.45f, 1f);
        [SerializeField] private Color maxedColor = new Color(1f, 0.85f, 0.3f, 1f);

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();
        private SkillNodeDefinition[] _nodes;

        private void Awake()
        {
            _nodes = tree.nodes;
            for (var i = 0; i < _nodes.Length; i++) CreateRow(_nodes[i], i);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<MetaChanged>(OnMetaChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<MetaChanged>(OnMetaChanged);
        }

        private void CreateRow(SkillNodeDefinition node, int index)
        {
            var column = branchColumns[(int)node.branch];
            var button = Instantiate(nodeTemplate, column);
            button.gameObject.SetActive(true);
            button.gameObject.name = "Node_" + node.id;
            var id = node.id;
            button.onClick.AddListener(() => EventBus.Publish(new TreeUpgradeRequested(id)));
            UiIcon.Show(UiIcon.Find(button.transform), iconSet.Node(id));
            _buttons.Add(button);
            _labels.Add(button.GetComponentInChildren<TMP_Text>());
        }

        private void OnMetaChanged(MetaChanged evt)
        {
            var meta = new MetaProgress(tree, equipment, evt.State);
            for (var i = 0; i < _nodes.Length; i++) Apply(i, StateOf(tree, _nodes[i], meta), meta);
            summaryLabel.SetText("Seviye {0}/{1}   Gold {2}", meta.TotalTreeLevels, meta.TotalTreeMaxLevels, meta.Gold);
        }

        private void Apply(int index, NodeState state, MetaProgress meta)
        {
            var node = _nodes[index];
            var label = _labels[index];
            label.SetText(Describe(tree, node, meta));
            label.color = ColorOf(state);
            _buttons[index].interactable = state == NodeState.Buyable;
        }

        public static string BranchName(SkillBranch branch)
        {
            switch (branch)
            {
                case SkillBranch.Combat: return "Savaş";
                case SkillBranch.Endurance: return "Dayanıklılık";
                default: return "Zenginlik";
            }
        }

        public static NodeState StateOf(SkillTreeConfig tree, SkillNodeDefinition node, MetaProgress meta)
        {
            var level = meta.Level(node.id);
            if (SkillTreeModel.IsMaxed(node, level)) return NodeState.Maxed;
            if (!SkillTreeModel.RequirementMet(tree, node, meta.Data)) return NodeState.Locked;
            return meta.Gold >= node.Cost(level) ? NodeState.Buyable : NodeState.TooExpensive;
        }

        /// <summary>Düğmenin metni: ad, etki, seviye ve durum satırı (fiyat ya da kilit ya da maks).</summary>
        public static string Describe(SkillTreeConfig tree, SkillNodeDefinition node, MetaProgress meta)
        {
            var level = meta.Level(node.id);
            var text = $"{node.displayName}\n{node.effectText}\nSeviye {level}/{node.maxLevel}";
            return text + "\n" + StateText(tree, node, meta, level);
        }

        private static string StateText(SkillTreeConfig tree, SkillNodeDefinition node, MetaProgress meta, int level)
        {
            switch (StateOf(tree, node, meta))
            {
                case NodeState.Maxed: return "Maks";
                case NodeState.Locked:
                    var required = tree.Find(node.requiresId);
                    var requiredName = required != null ? required.displayName : node.requiresId;
                    return $"Kilitli: {requiredName} {node.requiresLevel}";
                default: return $"{node.Cost(level)} gold";
            }
        }

        private Color ColorOf(NodeState state)
        {
            switch (state)
            {
                case NodeState.Buyable: return buyableColor;
                case NodeState.TooExpensive: return tooExpensiveColor;
                case NodeState.Locked: return lockedColor;
                default: return maxedColor;
            }
        }
    }
}
