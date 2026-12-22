using System.Collections.Generic;
using LastLantern.Combat;
using LastLantern.Combat.Enemies;
using LastLantern.Combat.Hero;
using LastLantern.Core.Run;
using UnityEngine;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>BalanceRun'un savaş odası ve boss savaşı.</summary>
    internal sealed partial class BalanceRun
    {
        /// <summary>
        /// Savaş odası ya da boss savaşı: boss null ise oda düşmanları, değilse boss (ve çağırdıkları).
        /// Her adımda önce bekleme sayaçları işler, düşmanlar vurur, HP akar, sonra kahraman vurur ve
        /// ölen düşmanların gold'u toplanır (Python modelinin combat döngüsüyle aynı sıra).
        /// </summary>
        private void Fight(List<BalanceFoe> foes, BalanceBoss boss, int turn)
        {
            _nextTapAt = 0f;
            _chase = null;
            // Oyunda oto-atak oda başında hemen vurur; Python modeli ilk vuruşu 1 sn'ye koyar. Burada Python'a
            // uyulur: ilk (anındaki) vuruş harcanır, hasar uygulanmaz.
            if (_hero.AutoAttackUnlocked) _hero.TryAutoAttack(true);

            for (var time = 0f; ; time += Step)
            {
                PassTime(Step);

                var someoneAlive = false;
                for (var i = 0; i < foes.Count; i++)
                {
                    var foe = foes[i];
                    if (!foe.Alive) continue;
                    someoneAlive = true;
                    if (foe.SpawnAt <= time) FoeActs(foe);
                }

                if (boss != null) BossActs(boss, foes, turn, time);
                if (Drain(Step)) return;
                HeroAttacks(foes, boss, time);
                CollectDead(foes);

                if (someoneAlive || (boss != null && !boss.State.IsDead)) continue;
                if (boss != null) BossWon();
                return;
            }
        }

        private void BossFight()
        {
            Fight(new List<BalanceFoe>(), new BalanceBoss(_a.Boss), _a.Run.bossTurn);
        }

        private List<BalanceFoe> NewFoes(RoomPlan plan, int turn)
        {
            var foes = new List<BalanceFoe>(plan.Spawns.Count);
            var spawns = plan.Spawns;
            for (var i = 0; i < spawns.Count; i++) foes.Add(NewFoe(spawns[i].Enemy, turn, spawns[i].Time));
            return foes;
        }

        private BalanceFoe NewFoe(EnemyConfig config, int turn, float spawnAt)
        {
            return new BalanceFoe(config,
                config.maxHealth * CombatScaling.HealthMultiplier(_a.Scaling, turn),
                config.DamagePerHit * CombatScaling.DamageMultiplier(_a.Scaling, turn),
                CombatScaling.Gold(_a.Scaling, config.gold, turn),
                config.gold * CombatScaling.GoldMultiplier(_a.Scaling, turn),
                spawnAt, _a.Scaling.spawnDistance);
        }

        /// <summary>Düşmanın bu adımdaki hareketi: kaçıyor, yaklaşıyor ya da vuruyor.</summary>
        private void FoeActs(BalanceFoe foe)
        {
            if (foe.Brain.IsFleeing)
            {
                if (foe.Brain.Tick(Step, foe.Distance).Escaped)
                {
                    foe.Alive = false;
                    if (_chase == foe) _chase = null;
                }
                return;
            }

            if (foe.Distance > foe.Config.attackRange + CombatTime.RangeTolerance)
            {
                foe.Distance = Mathf.Max(foe.Config.attackRange, foe.Distance - foe.Config.moveSpeed * Step);
                return;
            }

            var intent = foe.Brain.Tick(Step, foe.Distance);
            PlanDodge(foe);
            for (var i = 0; i < intent.Hits; i++) HitHero(foe.DamagePerHit, foe);
        }

        /// <summary>Boss'un bu adımdaki saldırıları; faz 2'de Sülükleri odaya ekler.</summary>
        private void BossActs(BalanceBoss boss, List<BalanceFoe> foes, int turn, float time)
        {
            var intent = boss.Brain.Tick(Step);
            if (intent.Summon)
            {
                for (var i = 0; i < _a.Boss.summonCount; i++)
                {
                    foes.Add(NewFoe(_a.Boss.summon, turn, time + i * _a.Boss.summonSpacing));
                }
            }

            // Dalga telegraph'ı: başlarken kaçınıp kaçınılmayacağına karar verilir, vuruştan 0,3 sn önce kaydırılır.
            var telegraphing = boss.Brain.IsWaveTelegraphing;
            if (telegraphing && !boss.WasTelegraphing)
            {
                boss.WasTelegraphing = true;
                boss.DodgeWave = _rng.NextDouble() < _p.DodgeChance;
            }
            else if (!telegraphing)
            {
                boss.WasTelegraphing = false;
            }
            else if (boss.DodgeWave && boss.Brain.WaveTelegraphRemaining <= 0.3f && !_defense.IsDodging && _hero.TryDodge())
            {
                _defense.StartDodge(_combat.dodgeDuration);
            }

            for (var i = 0; i < intent.Hits; i++) HitHero(_a.Boss.hitDamage, null);
            if (intent.WaveLanded) HitHero(_a.Boss.waveDamage, null);
        }

        /// <summary>Golem telegraph'ı: başlarken kaçınılacağına karar verilir, vuruştan 0,3 sn önce kaydırılır.</summary>
        private void PlanDodge(BalanceFoe foe)
        {
            if (!foe.Brain.IsTelegraphing)
            {
                foe.WasTelegraphing = false;
                return;
            }

            if (!foe.WasTelegraphing)
            {
                foe.WasTelegraphing = true;
                foe.WillDodge = _rng.NextDouble() < _p.DodgeChance;
            }
            else if (foe.WillDodge && foe.Brain.TelegraphRemaining <= 0.3f && !_defense.IsDodging && _hero.TryDodge())
            {
                _defense.StartDodge(_combat.dodgeDuration);
            }
        }

        /// <summary>Düşman vuruşu: HeroDefense gibi kaçınma süzgecinden geçer, zırh HealthModel'de.</summary>
        private void HitHero(float damage, BalanceFoe source)
        {
            var passed = _defense.Resolve(damage);
            if (passed <= 0f) return;

            _health.TakeDamage(passed);
            if (source != null && source.Brain.NotifyHitLanded())
            {
                // Fener Hırsızı'nın ilk isabeti: çalar ve kaçar; oyuncu belli olasılıkla kovalar.
                var stolen = _wallet.Steal(source.Config.stealFraction);
                source.Brain.SetStolenGold(stolen);
                _chase = _rng.NextDouble() < _p.ChaseThiefChance ? source : null;
            }
            PotionCheck();
        }

        /// <summary>
        /// Kahramanın vuruşları: Python modelindeki gibi her (tık bekleme + tepki) saniyede bir dokunuş,
        /// isabet ederse hasar; oto-atak en yakın hedefe (düşman yoksa boss'a).
        /// </summary>
        private void HeroAttacks(List<BalanceFoe> foes, BalanceBoss boss, float time)
        {
            var target = Target(foes, time);
            var bossAlive = boss != null && !boss.State.IsDead;
            if (target == null && !bossAlive) return;

            if (time >= _nextTapAt)
            {
                _nextTapAt = time + _hero.TapCooldown + _p.ReactSeconds;
                if (_rng.NextDouble() < _p.TapAccuracy && _hero.TryTap())
                {
                    var damage = TapDamage.Tap(_combat, (float)_rng.NextDouble());
                    if (target != null) target.State.TakeDamage(damage);
                    else boss.State.TakeDamage(damage);
                }
            }

            if (!_hero.TryAutoAttack(true)) return;

            var auto = TapDamage.Auto(_combat);
            var nearest = Nearest(foes, time);
            if (nearest != null) nearest.State.TakeDamage(auto);
            else if (bossAlive) boss.State.TakeDamage(auto);
        }

        /// <summary>Vurulacak düşman: kovalanan Hırsız yoksa en yakındaki.</summary>
        private BalanceFoe Target(List<BalanceFoe> foes, float time)
        {
            if (_chase != null && _chase.Alive && _chase.SpawnAt <= time) return _chase;
            return Nearest(foes, time);
        }

        private static BalanceFoe Nearest(List<BalanceFoe> foes, float time)
        {
            BalanceFoe nearest = null;
            var best = float.MaxValue;
            for (var i = 0; i < foes.Count; i++)
            {
                var foe = foes[i];
                if (!foe.Alive || foe.SpawnAt > time || foe.Distance >= best) continue;
                best = foe.Distance;
                nearest = foe;
            }
            return nearest;
        }

        /// <summary>Bu adımda ölen düşmanlar: gold (Altın Avcısı ile) ve kaçmadan öldürülen Hırsız'ın geri verdiği.</summary>
        private void CollectDead(List<BalanceFoe> foes)
        {
            for (var i = 0; i < foes.Count; i++)
            {
                var foe = foes[i];
                if (!foe.Alive || !foe.State.IsDead) continue;

                foe.Alive = false;
                _wallet.Add(_assumptions == BalanceAssumptions.PythonModel
                    ? Mathf.RoundToInt(foe.GoldValue * _stats.GoldMultiplier)   // Python: tek yuvarlama
                    : Multiplied(foe.State.Gold));                            // oyun: yuvarlanmış gold × çarpan
                _wallet.Add(foe.Brain.GoldToReturnOnDeath());
                if (_chase == foe) _chase = null;
            }
        }

        private void BossWon()
        {
            Won = true;
            _wallet.Add(Multiplied(_a.Boss.gold));
            _wallet.AddOre(_a.Boss.ore);
        }
    }
}
