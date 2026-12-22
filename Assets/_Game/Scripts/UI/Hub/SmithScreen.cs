using System.Collections.Generic;
using LastLantern.Combat.Hero;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using LastLantern.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Demirci ekranı: kılıç ve zırh için birer satır. Etkiyi, seviyeyi ve fiyatı (gold + ore) gösterir;
    /// maksimumdaysa "Maks". Yalnızca alınabilir olduğunda basılır. Satırlar şablondan üretilir.
    /// </summary>
    public sealed class SmithScreen : MonoBehaviour
    {
        [SerializeField] private SkillTreeConfig tree;
        [SerializeField] private EquipmentConfig equipment;
        [SerializeField] private HeroCombatConfig combat;

        [Tooltip("Satırların üretileceği kap; kılıç üstte, zırh altta.")]
        [SerializeField] private RectTransform rows;

        [Tooltip("Devre dışı şablon; her ekipman için bir kopyası yapılır.")]
        [SerializeField] private Button rowTemplate;

        [SerializeField] private TMP_Text summaryLabel;
        [SerializeField] private IconSet iconSet;

        [Header("Durum renkleri")]
        [SerializeField] private Color buyableColor = Color.white;
        [SerializeField] private Color tooExpensiveColor = new Color(0.6f, 0.6f, 0.6f, 1f);
        [SerializeField] private Color maxedColor = new Color(1f, 0.85f, 0.3f, 1f);

        private static readonly EquipmentKind[] Kinds = { EquipmentKind.Sword, EquipmentKind.Armor };

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();

        private void Awake()
        {
            foreach (var kind in Kinds)
            {
                var button = Instantiate(rowTemplate, rows);
                button.gameObject.SetActive(true);
                button.gameObject.name = kind + "Row";
                var toBuy = kind;
                button.onClick.AddListener(() => EventBus.Publish(new EquipmentUpgradeRequested(toBuy)));
                UiIcon.Show(UiIcon.Find(button.transform), iconSet.Equipment(kind));
                _buttons.Add(button);
                _labels.Add(button.GetComponentInChildren<TMP_Text>());
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<MetaChanged>(OnMetaChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<MetaChanged>(OnMetaChanged);
        }

        private void OnMetaChanged(MetaChanged evt)
        {
            var meta = new MetaProgress(tree, equipment, evt.State);
            for (var i = 0; i < Kinds.Length; i++)
            {
                var kind = Kinds[i];
                var buyable = meta.CanBuy(kind);
                var label = _labels[i];
                label.SetText(Describe(equipment, kind, meta, combat.tapDamage));
                label.color = meta.IsMaxed(kind) ? maxedColor : buyable ? buyableColor : tooExpensiveColor;
                _buttons[i].interactable = buyable;
            }

            summaryLabel.SetText("Gold {0}   Ore {1}", meta.Gold, meta.Ore);
        }

        public static string Name(EquipmentKind kind)
        {
            return kind == EquipmentKind.Sword ? "Kılıç" : "Zırh";
        }

        /// <summary>Satırın metni: ad, etki, seviye ve fiyat (gold + ore) ya da "Maks".</summary>
        public static string Describe(EquipmentConfig equipment, EquipmentKind kind, MetaProgress meta, float baseTapDamage)
        {
            var level = meta.Level(kind);
            var max = meta.MaxLevel(kind);
            string effect;
            if (kind == EquipmentKind.Sword)
            {
                effect = $"Tık hasarı {EquipmentModel.SwordDamage(equipment, baseTapDamage, level):0.#}";
            }
            else
            {
                var armor = EquipmentModel.Armor(equipment, 0f, level);
                effect = armor > 0f ? $"Alınan hasar −%{armor * 100f:0}" : "Hasar azalması yok";
            }
            var price = meta.IsMaxed(kind)
                ? "Maks"
                : $"{meta.GoldCost(kind)} gold + {meta.OreCost(kind)} ore";
            return $"{Name(kind)}\n{effect}\nSeviye {level}/{max}\n{price}";
        }
    }
}
