namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Kalıcı ilerlemenin işlemleri: banka, düğüm ve ekipman satın alma, en ucuz yükseltme. Saf C#.
    /// Veriyi (SaveData) sahibinin adına değiştirir; diske yazmak sahibinin işidir (MetaStore, RunWallet).
    /// </summary>
    public sealed class MetaProgress
    {
        private readonly SkillTreeConfig _tree;
        private readonly EquipmentConfig _equipment;

        public SaveData Data { get; }

        public int Gold => Data.gold;
        public int Ore => Data.ore;

        public MetaProgress(SkillTreeConfig tree, EquipmentConfig equipment, SaveData data)
        {
            _tree = tree;
            _equipment = equipment;
            Data = data;
        }

        /// <summary>Verinin kopyası üzerinde çalışan eşi; asıl veri değişmez (sefer ortası kaydı).</summary>
        public MetaProgress Copy()
        {
            return new MetaProgress(_tree, _equipment, Data.Clone());
        }

        // ---- Kandil Ağacı ----

        public int Level(string nodeId)
        {
            return Data.TreeLevel(nodeId);
        }

        public bool IsMaxed(string nodeId)
        {
            var node = _tree.Find(nodeId);
            return node != null && SkillTreeModel.IsMaxed(node, Level(nodeId));
        }

        public bool RequirementMet(string nodeId)
        {
            return SkillTreeModel.RequirementMet(_tree, _tree.Find(nodeId), Data);
        }

        public bool IsAvailable(string nodeId)
        {
            return SkillTreeModel.IsAvailable(_tree, _tree.Find(nodeId), Data);
        }

        /// <returns>Bir sonraki seviyenin gold fiyatı; düğüm yoksa 0.</returns>
        public int Cost(string nodeId)
        {
            return SkillTreeModel.Cost(_tree.Find(nodeId), Data);
        }

        /// <summary>Alınabilir (maksimumda değil, gereksinimi tamam) ve gold'u yetiyor.</summary>
        public bool CanBuy(string nodeId)
        {
            return IsAvailable(nodeId) && Gold >= Cost(nodeId);
        }

        /// <summary>Düğümü bir seviye yükseltir: gold düşer, seviye artar.</summary>
        /// <returns>Alındıysa true.</returns>
        public bool TryBuy(string nodeId)
        {
            if (!CanBuy(nodeId)) return false;
            Data.gold -= Cost(nodeId);
            Data.SetTreeLevel(nodeId, Level(nodeId) + 1);
            return true;
        }

        public int TotalTreeLevels => SkillTreeModel.TotalLevels(_tree, Data);
        public int TotalTreeMaxLevels => SkillTreeModel.TotalMaxLevels(_tree);

        // ---- Demirci ----

        public int Level(EquipmentKind kind)
        {
            return kind == EquipmentKind.Sword ? Data.swordLevel : Data.armorLevel;
        }

        public int MaxLevel(EquipmentKind kind)
        {
            return EquipmentModel.MaxLevel(_equipment, kind);
        }

        public bool IsMaxed(EquipmentKind kind)
        {
            return EquipmentModel.IsMaxed(_equipment, kind, Level(kind));
        }

        public int GoldCost(EquipmentKind kind)
        {
            return EquipmentModel.GoldCost(_equipment, kind, Level(kind));
        }

        public int OreCost(EquipmentKind kind)
        {
            return EquipmentModel.OreCost(_equipment, kind, Level(kind));
        }

        public bool CanBuy(EquipmentKind kind)
        {
            return !IsMaxed(kind) && Gold >= GoldCost(kind) && Ore >= OreCost(kind);
        }

        /// <summary>Ekipmanı bir seviye yükseltir: gold ve ore düşer, seviye artar.</summary>
        /// <returns>Alındıysa true.</returns>
        public bool TryBuy(EquipmentKind kind)
        {
            if (!CanBuy(kind)) return false;
            Data.gold -= GoldCost(kind);
            Data.ore -= OreCost(kind);
            if (kind == EquipmentKind.Sword) Data.swordLevel++;
            else Data.armorLevel++;
            return true;
        }

        public float SwordDamage(float baseTapDamage)
        {
            return EquipmentModel.SwordDamage(_equipment, baseTapDamage, Data.swordLevel);
        }

        public float Armor(float baseArmor)
        {
            return EquipmentModel.Armor(_equipment, baseArmor, Data.armorLevel);
        }

        // ---- En iyi tur ----

        public int BestTurn => Data.bestTurn;

        public void RecordTurn(int turn)
        {
            if (turn > Data.bestTurn) Data.bestTurn = turn;
        }

        // ---- Banka ----

        public void AddGold(int amount)
        {
            if (amount > 0) Data.gold += amount;
        }

        public void AddOre(int amount)
        {
            if (amount > 0) Data.ore += amount;
        }

        /// <summary>
        /// Yükseltme garantisinin ölçütü: şu an alınabilir (maksimumda değil, gereksinimi tamam) ve
        /// ore'u mevcut ore'a yeten yükseltmeler arasındaki en düşük gold fiyatı.
        /// </summary>
        /// <returns>En ucuz yükseltmenin gold fiyatı; alınabilir yükseltme kalmadıysa -1.</returns>
        public int CheapestUpgradeGoldCost()
        {
            var cheapest = -1;
            if (_tree != null && _tree.nodes != null)
            {
                foreach (var node in _tree.nodes)
                {
                    if (node == null || !SkillTreeModel.IsAvailable(_tree, node, Data)) continue;
                    var cost = node.Cost(Data.TreeLevel(node.id));
                    if (cheapest < 0 || cost < cheapest) cheapest = cost;
                }
            }

            if (_equipment != null)
            {
                foreach (var kind in new[] { EquipmentKind.Sword, EquipmentKind.Armor })
                {
                    if (IsMaxed(kind) || Ore < OreCost(kind)) continue;
                    var cost = GoldCost(kind);
                    if (cheapest < 0 || cost < cheapest) cheapest = cost;
                }
            }
            return cheapest;
        }
    }
}
