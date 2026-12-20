using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastLantern.Combat.Enemies;
using LastLantern.Combat.Hero;
using LastLantern.Core.Movement;
using LastLantern.Core.Oil;
using LastLantern.Core.Run;
using LastLantern.Events;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Denge simülasyonu: gerçek asset değerleriyle sahnedeki akışı saf modeller üzerinde oynatır.
    /// Pasif bot hiçbir şeye dokunmaz; becerikli bot Parlama'yı hazır oldukça kullanır ve
    /// Golem telegraph'ında kaçınır. Rapor: Logs/balance-report.txt.
    /// </summary>
    [Explicit("Denge raporu; elle çalıştırılır.")]
    public class BalanceSimulation
    {
        private const int Seeds = 200;
        private const float Step = 1f / 60f;
        private const float MaxSeconds = 900f;
        private const string DataPath = "Assets/_Game/Data/Run/";

        private sealed class SimEnemy
        {
            public EnemyConfig Config;
            public EnemyState State;
            public EnemyBrain Brain;
            public float Z;
            public float Lane;
        }

        public struct RunResult
        {
            public int DeathRoom; // 1–8; 0 = koridorun sonuna canlı ulaştı
            public float Seconds;
            public int Sparks;
        }

        private OilConfig _oil;
        private MovementConfig _movement;
        private CorridorConfig _corridor;
        private RunLayoutConfig _layout;
        private HeroCombatConfig _hero;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _oil = Load<OilConfig>("OilConfig");
            _movement = Load<MovementConfig>("MovementConfig");
            _corridor = Load<CorridorConfig>("CorridorConfig");
            _layout = Load<RunLayoutConfig>("RunLayoutConfig");
            _hero = Load<HeroCombatConfig>("HeroCombatConfig");
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        private static T Load<T>(string name) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(DataPath + name + ".asset");
            Assert.IsNotNull(asset, name);
            return asset;
        }

        [Test]
        public void PassiveAndSkilledBots_MeetGddTargets()
        {
            var passive = Enumerable.Range(1, Seeds).Select(seed => Simulate(seed, false)).ToList();
            var skilled = Enumerable.Range(1, Seeds).Select(seed => Simulate(seed, true)).ToList();

            var report = new StringBuilder();
            Describe(report, "Pasif bot", passive);
            Describe(report, "Becerikli bot", skilled);
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/balance-report.txt", report.ToString());
            TestContext.WriteLine(report.ToString());

            var passedFirstTwo = passive.Count(r => r.DeathRoom == 0 || r.DeathRoom > 2) / (float)Seeds;
            var diedInFiveOrSix = passive.Count(r => r.DeathRoom == 5 || r.DeathRoom == 6) / (float)Seeds;
            Assert.GreaterOrEqual(passedFirstTwo, 0.95f, "Pasif bot ilk 2 odayı geçmeli");
            Assert.GreaterOrEqual(diedInFiveOrSix, 0.6f, "Pasif bot büyük ihtimalle 5–6. odada ölmeli");
            Assert.Greater(Progress(skilled), Progress(passive), "Becerikli bot daha ileri gitmeli");
        }

        private static float Progress(List<RunResult> runs)
        {
            return (float)runs.Average(r => r.DeathRoom == 0 ? 9 : r.DeathRoom);
        }

        private static void Describe(StringBuilder sb, string title, List<RunResult> runs)
        {
            sb.AppendLine($"{title} ({runs.Count} seed)");
            for (var room = 1; room <= 8; room++)
            {
                var n = runs.Count(r => r.DeathRoom == room);
                sb.AppendLine($"  {room}. odada öldü: {n,3} (%{100f * n / runs.Count:0})");
            }
            var alive = runs.Count(r => r.DeathRoom == 0);
            sb.AppendLine($"  Sona ulaştı: {alive,3} (%{100f * alive / runs.Count:0})");
            sb.AppendLine($"  Ortalama süre: {runs.Average(r => r.Seconds):0} sn, ortalama Kıvılcım: {runs.Average(r => r.Sparks):0.0}");
        }

        public RunResult Simulate(int seed, bool skilled)
        {
            EventBus.Clear();
            var oil = new OilModel(_oil.maxOil, _oil.drainPerSecond);
            var hero = new HeroCombatState(_hero);
            var defense = new DefenseModel();
            var bottles = BottlePlacement.Plan(_corridor, seed);
            var enemies = new List<SimEnemy>();
            var plan = new List<SpawnEntry>();
            var sparks = 0;
            var nextId = 0;

            var heroZ = _movement.startOffset;
            var stopZ = _corridor.TotalLength - _movement.endStopMargin;
            var roomsEntered = 0;
            var inCombat = false;
            var combatElapsed = 0f;
            var nextSpawn = 0;
            var combatHeroZ = 0f;
            var room = (RoomConfig)null;

            for (var time = 0f; time < MaxSeconds; time += Step)
            {
                // Hareket ve odaya giriş
                if (!inCombat)
                {
                    heroZ = Mathf.Min(heroZ + _movement.walkSpeed * Step, stopZ);
                    var triggerZ = roomsEntered * _corridor.roomLength + _layout.combatEntryOffset;
                    if (roomsEntered < _corridor.roomCount && heroZ >= triggerZ)
                    {
                        room = _layout.RoomAt(roomsEntered);
                        plan = RoomSpawnPlanner.Plan(room, seed, roomsEntered);
                        roomsEntered++;
                        if (plan.Count > 0)
                        {
                            inCombat = true;
                            combatElapsed = 0f;
                            nextSpawn = 0;
                            combatHeroZ = heroZ;
                        }
                    }
                }

                // Şişeler: kahraman kapsülü (0,3) + şişe yarıçapı değince alınır
                var reach = 0.3f + _corridor.bottleDiameter * 0.5f;
                for (var i = bottles.Count - 1; i >= 0; i--)
                {
                    if (heroZ + reach < bottles[i]) continue;
                    oil.Add(_oil.bottleAmount);
                    bottles.RemoveAt(i);
                }

                // Doğma
                if (inCombat)
                {
                    combatElapsed += Step;
                    while (nextSpawn < plan.Count && plan[nextSpawn].Time <= combatElapsed)
                    {
                        var entry = plan[nextSpawn++];
                        var state = new EnemyState(nextId++, entry.Enemy.maxHealth, entry.Enemy.sparks);
                        enemies.Add(new SimEnemy
                        {
                            Config = entry.Enemy, State = state, Brain = new EnemyBrain(entry.Enemy, state),
                            Z = combatHeroZ + room.spawnDistance, Lane = entry.Lane
                        });
                    }
                }

                // Kahraman
                hero.Tick(Step);
                defense.Tick(Step);
                if (skilled) PlaySkilled(hero, defense, enemies, heroZ, oil, ref sparks);

                var target = Nearest(enemies, heroZ);
                if (hero.TryAutoAttack(target != null)) Damage(target, _hero.autoAttackDamage, 0f, oil, ref sparks);

                // Düşmanlar
                for (var i = enemies.Count - 1; i >= 0; i--)
                {
                    var e = enemies[i];
                    if (e.State.IsDead) { enemies.RemoveAt(i); continue; }

                    var intent = e.Brain.Tick(Step, e.Z - heroZ);
                    if (intent.Move > 0) e.Z = Mathf.Max(e.Z - e.Config.moveSpeed * Step, heroZ + e.Config.attackRange);
                    else if (intent.Move < 0) e.Z += e.Config.fleeSpeed * Step;

                    for (var h = 0; h < intent.Hits; h++)
                    {
                        var landed = defense.Resolve(e.Config.DamagePerHit);
                        if (landed <= 0f) continue;
                        oil.TakeDamage(landed);
                        oil.TakeDamage(e.Brain.NotifyHitLanded());
                    }

                    if (intent.Escaped) enemies.RemoveAt(i);
                }

                oil.Tick(Step);
                if (oil.IsDepleted)
                {
                    var deathRoom = Mathf.Clamp(Mathf.FloorToInt(heroZ / _corridor.roomLength) + 1, 1, _corridor.roomCount);
                    return new RunResult { DeathRoom = deathRoom, Seconds = time, Sparks = sparks };
                }

                if (inCombat && nextSpawn >= plan.Count && enemies.Count == 0) inCombat = false;
                if (!inCombat && heroZ >= stopZ) return new RunResult { DeathRoom = 0, Seconds = time, Sparks = sparks };
            }

            return new RunResult { DeathRoom = 0, Seconds = MaxSeconds, Sparks = sparks };
        }

        private void PlaySkilled(HeroCombatState hero, DefenseModel defense, List<SimEnemy> enemies, float heroZ,
            OilModel oil, ref int sparks)
        {
            if (hero.FlareReady && enemies.Any(e => InCone(e, heroZ)) && hero.TryFlare())
            {
                foreach (var e in enemies.Where(e => InCone(e, heroZ)).ToList())
                {
                    e.State.Stun(_hero.flareStunSeconds);
                    Damage(e, _hero.flareDamage, 0f, oil, ref sparks);
                }
            }

            var golemAboutToHit = enemies.Any(e => e.Brain.IsTelegraphing && e.Brain.TelegraphRemaining <= 0.3f);
            if (golemAboutToHit && !defense.IsDodging && hero.TryDodge()) defense.StartDodge(_hero.dodgeDuration);
        }

        private bool InCone(SimEnemy e, float heroZ)
        {
            return !e.State.IsDead && FlareCone.Contains(new Vector3(0f, 0f, heroZ), Vector3.forward, Position(e),
                _hero.flareConeAngle, _hero.flareRange);
        }

        private SimEnemy Nearest(List<SimEnemy> enemies, float heroZ)
        {
            SimEnemy best = null;
            var bestDistance = _hero.autoAttackRange;
            var origin = new Vector3(0f, 0f, heroZ);
            foreach (var e in enemies)
            {
                if (e.State.IsDead) continue;
                var distance = Vector3.Distance(origin, Position(e));
                if (distance > bestDistance) continue;
                bestDistance = distance;
                best = e;
            }
            return best;
        }

        private static Vector3 Position(SimEnemy e)
        {
            return new Vector3(e.Lane, e.Config.size.y * 0.5f, e.Z);
        }

        private static void Damage(SimEnemy e, float amount, float stun, OilModel oil, ref int sparks)
        {
            e.State.Stun(stun);
            e.State.TakeDamage(amount);
            if (!e.State.IsDead) return;
            sparks += e.Config.sparks;
            oil.Add(e.Brain.OilToReturnOnDeath());
        }
    }
}
