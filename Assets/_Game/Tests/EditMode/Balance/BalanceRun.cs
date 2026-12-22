using System.Collections.Generic;
using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using LastLantern.Core.Run;
using LastLantern.Progression;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Bir seferin simülasyonu. Oyunun gerçek sınıflarını (HeroStatsBuilder, RoomOfferGenerator,
    /// RoomSpawnPlanner, EnemyBrain, HealthModel, DefenseModel, HeroCombatState, MineModel, ChestModel,
    /// BossBrain) sabit zaman adımıyla çalıştırır; aralarındaki bağlantıyı sahne bileşenleri yerine
    /// bu sınıf kurar. Zaman adımı Python modelindeki gibi 0,1 sn'dir: sayaçlar aynı parçalara bölünür.
    /// Oyun kipinde (Game) akış oyundaki gibidir: maden damarlar bitince erken biter ve sonuç yazısı süresince
    /// akma sürer; madende ölen oyuncu kırdığı damarların ore'unu alır; sandık ibre ilk geçişte durdurulunca
    /// biter (sonuç yazısı dahil); boss faz 2'de durmaz, Sülükler boss ile birlikte saldırır.
    /// </summary>
    /// <summary>
    /// Simülasyonun akış varsayımları. Game: oyunun gerçek akışı. PythonModel: tools/sim'in basitleştirmeleri
    /// (madenin ore'u baştan verilir ve maden her zaman 6 sn sürer; sandık 4 sn sürer; Altın Avcısı gold'u
    /// tek yuvarlamayla çarpar). İkincisi, C# simülasyonunun Python modeliyle aynı varsayımlar altında aynı
    /// sonucu verdiğini ölçmek içindir.
    /// </summary>
    internal enum BalanceAssumptions
    {
        Game,
        PythonModel
    }

    internal sealed partial class BalanceRun
    {
        private const float Step = 0.1f;

        /// <summary>HP bu oranın altına inince ve iksir varsa iksir içilir (oyuncu modeli).</summary>
        private const float PotionBelow = 0.30f;

        private readonly BalanceAssets _a;
        private readonly BalancePlayer _p;
        private readonly BalanceAssumptions _assumptions;
        private readonly System.Random _rng;
        private readonly int _seed;
        private readonly HeroStats _stats;
        private readonly HeroCombatConfig _combat;
        private readonly HeroCombatState _hero;
        private readonly DefenseModel _defense;
        private readonly HealthModel _health;
        private readonly PotionInventory _potions;
        private readonly RunWalletModel _wallet = new RunWalletModel();

        private BalanceFoe _chase;
        private float _nextTapAt;

        public int Turn { get; private set; }
        public bool Won { get; private set; }
        public float Seconds { get; private set; }
        public int Gold => _wallet.Gold;
        public int Ore => _wallet.Ore;

        /// <summary>Karşılaştırma için sayılanlar.</summary>
        public float PickPower => _stats.PickPower;
        public int Combats { get; private set; }
        public int Mines { get; private set; }
        public int Chests { get; private set; }
        public bool DiedInMine { get; private set; }
        public int OreFromMines { get; private set; }
        public int OreFromChests { get; private set; }

        /// <summary>Tur 10'dan itibaren girilen madenler (damar başına ore iki katına çıkar).</summary>
        public int MinesLate { get; private set; }

        public BalanceRun(BalanceAssets assets, BalancePlayer player, HeroStats stats, HeroCombatConfig combat,
            System.Random rng, int seed, BalanceAssumptions assumptions = BalanceAssumptions.Game)
        {
            _a = assets;
            _p = player;
            _assumptions = assumptions;
            _stats = stats;
            _combat = combat;
            _rng = rng;
            _seed = seed;
            BalanceAssets.Apply(combat, stats);
            _hero = new HeroCombatState(combat);
            _defense = new DefenseModel();
            _health = new HealthModel(stats.MaxHealth, stats.Armor);
            _potions = new PotionInventory(assets.Health.maxPotions, stats.StartingPotions);
        }

        public void Play()
        {
            for (var turn = 1; turn <= _a.Run.turnCount; turn++)
            {
                Turn = turn;
                if (turn == _a.Run.campTurn)
                {
                    Camp();
                    if (_health.IsDead) return;   // Kampa yürürken öldü
                    continue;
                }
                if (turn == _a.Run.bossTurn)
                {
                    if (!Drain(_a.WalkSeconds)) BossFight();
                    return;
                }

                OfferTurn(turn);
                if (_health.IsDead) return;
            }
        }

        private void OfferTurn(int turn)
        {
            if (Drain(BalancePlayer.ChooseSeconds + _a.WalkSeconds)) return;

            var kinds = RoomOfferGenerator.Kinds(_a.Run, _seed, turn);
            var slot = Choose(kinds);
            switch (kinds[slot])
            {
                case RoomKind.Combat:
                    Combats++;
                    Fight(NewFoes(RoomSpawnPlanner.Plan(_a.Scaling, _seed, turn, slot), turn), null, turn);
                    break;
                case RoomKind.Mine:
                    Mines++;
                    Mine(turn, slot);
                    break;
                default:
                    Chests++;
                    Chest(turn, slot);
                    break;
            }

            if (_health.IsDead) return;
            _health.Heal(_stats.RegenPerTurn);
        }

        /// <summary>Düşük HP'de güvenli oda (önce sandık), yoksa ağırlıklı rastgele.</summary>
        private int Choose(List<RoomKind> kinds)
        {
            var chest = -1;
            var mine = -1;
            var total = 0f;
            var weights = new float[kinds.Count];
            for (var i = 0; i < kinds.Count; i++)
            {
                switch (kinds[i])
                {
                    case RoomKind.Mine:
                        mine = i;
                        weights[i] = _a.Run.mineWeight;
                        break;
                    case RoomKind.Chest:
                        chest = i;
                        weights[i] = _a.Run.chestWeight;
                        break;
                    default:
                        weights[i] = _a.Run.combatWeight;
                        break;
                }
                total += weights[i];
            }

            if (_health.Current < _health.Max * _p.LowHealthFraction && (chest >= 0 || mine >= 0)) return chest >= 0 ? chest : mine;

            var roll = _rng.NextDouble() * (total > 0f ? total : 1f);
            for (var i = 0; i < kinds.Count; i++)
            {
                roll -= weights[i];
                if (roll < 0.0) return i;
            }
            return kinds.Count - 1;
        }

        /// <summary>Zaman geçer: HP akar, beklemeler işler, gerekirse iksir içilir.</summary>
        /// <returns>Kahraman öldüyse true.</returns>
        private bool Drain(float seconds)
        {
            PassTime(seconds);
            Seconds += seconds;
            _health.Drain(seconds, _stats.DrainPerSecond);
            PotionCheck();
            return _health.IsDead;
        }

        private void PassTime(float seconds)
        {
            _hero.Tick(seconds);
            _defense.Tick(seconds);
        }

        private void PotionCheck()
        {
            if (_health.IsDead || _potions.Count <= 0) return;
            if (_health.Current >= _health.Max * PotionBelow) return;

            _potions.TryUse();
            _health.Heal(PotionInventory.HealAmount(_health.Max, _a.Health.potionHealFraction));
        }

        /// <summary>RunWallet gibi: Altın Avcısı çarpanı, en yakın tam sayıya (yarımlar çifte gider).</summary>
        private int Multiplied(int amount)
        {
            return Mathf.RoundToInt(amount * _stats.GoldMultiplier);
        }
    }
}
