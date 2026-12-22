using LastLantern.Core.Rooms;
using UnityEngine;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>BalanceRun'un maden, sandık ve kamp odaları.</summary>
    internal sealed partial class BalanceRun
    {
        /// <summary>
        /// Maden: damarlar gerçek MineModel'de; oyuncu saniyede profile kadar dokunur ve isabet edenler
        /// en düşük sıradaki kırılmamış damara gider. Süre dolunca ya da damarlar bitince oda biter
        /// (sonuç yazısı dahil); oyuncu ölene kadar kırdığı damarların ore'unu alır.
        /// </summary>
        private void Mine(int turn, int slot)
        {
            var plan = MineModel.Plan(_a.Mine, _seed, turn, slot);
            var model = new MineModel(plan.Cells.Count, _a.Mine.veinDurability, _stats.PickPower, MineModel.OreFor(_a.Mine, turn));
            if (turn >= _a.Mine.oreTurnStep) MinesLate++;
            if (_assumptions == BalanceAssumptions.PythonModel)
            {
                MineLikePython(model);
                return;
            }

            var interval = 1f / _p.VeinTapsPerSecond;
            var nextTap = 0f;
            for (var time = 0f; time < _a.Mine.durationSeconds - Step * 0.5f; time += Step)
            {
                while (nextTap <= time)
                {
                    nextTap += interval;
                    var index = FirstUnbroken(model);
                    if (index < 0) break;
                    if (_rng.NextDouble() < _p.VeinAccuracy)
                    {
                        var ore = model.Hit(index);
                        _wallet.AddOre(ore);
                        OreFromMines += ore;
                    }
                }

                if (model.AllBroken) break;
                if (Drain(Step))
                {
                    DiedInMine = true;
                    return;
                }
            }

            // Oyunda madenden sonra sonuç yazısı gösterilir; akma o sırada da sürer.
            if (Drain(_a.Mine.resultSeconds)) DiedInMine = true;
        }

        /// <summary>
        /// Python modelinin madeni: isabet eden dokunuşlar sayılır, kırılan damar = min(damar, isabet ÷ damar başına
        /// dokunuş); ore baştan verilir, sonra madenin tamamı (6 sn) akar. Madende ölen oyuncu da ore'u alır.
        /// </summary>
        private void MineLikePython(MineModel model)
        {
            var tapsPerVein = Mathf.CeilToInt(_a.Mine.veinDurability / _stats.PickPower - 1e-4f);   // Python: need = ceil(vein_hp / pick)
            var good = 0;
            var taps = (int)(_a.Mine.durationSeconds * _p.VeinTapsPerSecond);
            for (var i = 0; i < taps; i++)
            {
                if (_rng.NextDouble() < _p.VeinAccuracy) good++;
            }

            for (var i = 0; i < Mathf.Min(model.VeinCount, good / tapsPerVein) * tapsPerVein; i++) model.Hit(i / tapsPerVein);
            OreFromMines += model.OreMined;
            _wallet.AddOre(model.OreMined);
            if (Drain(_a.Mine.durationSeconds)) DiedInMine = true;
        }

        private static int FirstUnbroken(MineModel model)
        {
            for (var i = 0; i < model.VeinCount; i++)
            {
                if (!model.IsBroken(i)) return i;
            }
            return -1;
        }

        /// <summary>
        /// Sandık: yeşil bölgeyi tutturma ve mükemmel olasılığı oyuncu modelinden (Python: 0,55 ve 0,12 ×
        /// beceri × Sandık Gözü); ödül gerçek ChestModel'den. Süre oyundaki gibi: ibre ilk gidişinde
        /// durdurulur (rastgele 0–yarım periyot) artı sonuç yazısı.
        /// </summary>
        private void Chest(int turn, int slot)
        {
            var plan = ChestModel.Plan(_a.Chest, _seed, turn, slot);
            var hitChance = Mathf.Min(0.95f, 0.55f * _p.ChestSkill * _stats.ChestZone);
            var result = ChestResult.Miss;
            if (_rng.NextDouble() < hitChance)
            {
                result = _rng.NextDouble() < 0.12f * _p.ChestSkill ? ChestResult.Perfect : ChestResult.Hit;
            }

            var amount = ChestModel.Reward(_a.Chest, plan.Kind, result, turn);
            switch (plan.Kind)
            {
                case ChestRewardKind.Gold:
                    _wallet.Add(_assumptions == BalanceAssumptions.PythonModel
                        ? Mathf.RoundToInt((_a.Chest.goldBase + _a.Chest.goldPerTurn * turn) * ChestShare(result) * _stats.GoldMultiplier)
                        : Multiplied(amount));
                    break;
                case ChestRewardKind.Ore:
                    _wallet.AddOre(amount);
                    OreFromChests += amount;
                    break;
                default:
                    _potions.Add(amount);
                    break;
            }

            Drain(_assumptions == BalanceAssumptions.PythonModel
                ? BalancePlayer.PythonChestSeconds
                : (float)(_rng.NextDouble() * _a.Chest.needlePeriod * 0.5) + _a.Chest.resultSeconds);
        }

        /// <summary>Kamp: yürüyüş de akar; kampta HP dolar ve akma durur.</summary>
        private void Camp()
        {
            if (Drain(_a.WalkSeconds)) return;
            _health.HealFull();
            Seconds += BalancePlayer.CampSeconds;
        }

        /// <summary>ChestModel.Reward'un sonucu uygulama çarpanı (mükemmel, isabet, ıska).</summary>
        private float ChestShare(ChestResult result)
        {
            return result == ChestResult.Perfect ? _a.Chest.perfectMultiplier
                : result == ChestResult.Hit ? 1f
                : _a.Chest.missShare;
        }
    }
}
