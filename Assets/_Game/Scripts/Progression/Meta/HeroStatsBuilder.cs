using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using UnityEngine;

namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Taban ayarlar ve kayıttan o seferin kahraman değerlerini kurar. Saf C#. Kaynak: GDD bölüm 13.
    /// Düğüm etkileri: keskin tık hasarı +%10 · çabuk tık bekleme −0,1 sn · kritik +%3 ·
    /// ruh oto-atak %30 +%10/sv · beden maks HP +10 · fitil akma −%10 · nefes tur sonunda +2 HP ·
    /// çevik kaçınma bekleme −0,2 sn · erzak +1 iksir · altın gold +%10 · kazma +1 kazma gücü ·
    /// sandık yeşil bölge +%15.
    /// </summary>
    public static class HeroStatsBuilder
    {
        public static HeroStats Build(HeroCombatConfig combat, HealthConfig health, MineConfig mine,
            SkillTreeConfig tree, EquipmentConfig equipment, SaveData save)
        {
            var tapBonus = 0f;
            var cooldownCut = 0f;
            var critChance = 0f;
            var autoAttack = 0f;
            var maxHealth = 0f;
            var drainCut = 0f;
            var turnRegen = 0f;
            var dodgeCut = 0f;
            var startingPotions = 0f;
            var goldBonus = 0f;
            var pickPower = 0f;
            var chestZone = 0f;

            if (tree != null && tree.nodes != null)
            {
                foreach (var node in tree.nodes)
                {
                    if (node == null) continue;
                    var value = node.ValueAt(save.TreeLevel(node.id));
                    if (value == 0f) continue;

                    switch (node.effect)
                    {
                        case SkillEffect.TapDamage: tapBonus += value; break;
                        case SkillEffect.TapCooldown: cooldownCut += value; break;
                        case SkillEffect.CritChance: critChance += value; break;
                        case SkillEffect.AutoAttack: autoAttack += value; break;
                        case SkillEffect.MaxHealth: maxHealth += value; break;
                        case SkillEffect.DrainReduction: drainCut += value; break;
                        case SkillEffect.TurnRegen: turnRegen += value; break;
                        case SkillEffect.DodgeCooldown: dodgeCut += value; break;
                        case SkillEffect.StartingPotions: startingPotions += value; break;
                        case SkillEffect.GoldMultiplier: goldBonus += value; break;
                        case SkillEffect.PickPower: pickPower += value; break;
                        case SkillEffect.ChestZone: chestZone += value; break;
                    }
                }
            }

            var stats = new HeroStats
            {
                TapDamage = (EquipmentModel.SwordDamage(equipment, combat.tapDamage, save.swordLevel)) * (1f + tapBonus),
                TapCooldown = Mathf.Max(combat.tapCooldownMin, combat.tapCooldown - cooldownCut),
                CritChance = Mathf.Clamp01(combat.critChance + critChance),
                CritMultiplier = combat.critMultiplier,
                AutoAttackFraction = Mathf.Max(0f, autoAttack),
                DodgeCooldown = Mathf.Max(0f, combat.dodgeCooldown - dodgeCut),
                MaxHealth = Mathf.Max(1f, health.maxHealth + maxHealth),
                Armor = EquipmentModel.Armor(equipment, health.armor, save.armorLevel),
                DrainPerSecond = Mathf.Max(0f, health.hpDrainPerSecond * (1f - drainCut)),
                RegenPerTurn = Mathf.Max(0f, turnRegen),
                StartingPotions = health.startingPotions + Mathf.RoundToInt(startingPotions),
                GoldMultiplier = 1f + goldBonus,
                PickPower = Mathf.Max(0.01f, mine.pickPower + pickPower),
                ChestZone = 1f + chestZone
            };
            return stats;
        }
    }
}
