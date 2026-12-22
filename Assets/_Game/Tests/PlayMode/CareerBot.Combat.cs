using System.Collections;
using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Events;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>CareerBot'un savaş odası davranışı: iksir, telegraph'ta kaçınma, düşmana dokunma.</summary>
    public sealed partial class CareerBot
    {
        // Anahtar: telegraph yapan EnemyVisual (düşman ya da boss). Oda bitince temizlenir.
        private readonly Dictionary<EnemyVisual, float> _telegraphStart = new Dictionary<EnemyVisual, float>();
        private readonly HashSet<EnemyVisual> _dodgeDecided = new HashSet<EnemyVisual>();
        private float _nextTapAt;
        private float _dodgeReadyAt;
        private int _chaseId = -1;

        private IEnumerator Fight()
        {
            if (LowHealth(_profile.PotionBelow) && _potions > 0)
            {
                _potions--;
                EventBus.Publish(new PotionUseRequested());
            }

            var enemies = Object.FindObjectsByType<Enemy>();
            var dodge = DodgeIfTelegraphing(Object.FindObjectsByType<EnemyVisual>());
            if (dodge != null)
            {
                Dodges++;
                yield return dodge;
                yield break;
            }

            if (Time.time < _nextTapAt) yield break;
            var target = PickTarget(enemies);
            if (target == null || Eye == null) yield break;

            var position = Eye.WorldToScreenPoint(target.position);
            if (position.z <= 0f) yield break;

            // Hedefin üstünde arayüz varsa (ör. debug paneli) dokunuş oyuna ulaşmaz; deneme sayılmaz.
            var aim = position;
            if (_rng.NextDouble() >= _profile.TapAccuracy)
            {
                // Iskalama: düşmanın yanına dokunur.
                var direction = position.x < Screen.width * 0.5f ? 1f : -1f;
                aim.x += direction * MissOffsetPixels;
            }

            // Her deneme bekleme süresini başlatır (iskalayan dokunuş da), tıpkı Python modelindeki gibi.
            if (BotInput.IsOverUi(aim)) yield break;
            _nextTapAt = Time.time + _tapCooldown + _profile.ReactSeconds;
            Taps++;
            yield return BotInput.Tap(aim);
        }

        /// <returns>Bu karede kaçınılacaksa kaydırma; yoksa null. Kaçınma kararı telegraph başına bir kez verilir.</returns>
        private IEnumerator DodgeIfTelegraphing(EnemyVisual[] flashes)
        {
            foreach (var flash in flashes)
            {
                if (flash == null) continue;
                var key = flash;
                if (!flash.Telegraphing)
                {
                    _telegraphStart.Remove(key);
                    _dodgeDecided.Remove(key);
                    continue;
                }

                if (!_telegraphStart.TryGetValue(key, out var start))
                {
                    _telegraphStart[key] = start = Time.time;
                    if (IsGolem(flash.gameObject)) GolemTelegraphs++;
                }
                if (_dodgeDecided.Contains(key) || Time.time - start < _profile.DodgeLeadSeconds) continue;

                _dodgeDecided.Add(key);
                if (_rng.NextDouble() >= _profile.DodgeChance || Time.time < _dodgeReadyAt) continue;

                _dodgeReadyAt = Time.time + 2f;
                if (IsGolem(flash.gameObject)) GolemDodges++;
                var middle = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
                return BotInput.Swipe(middle, middle + Vector2.right * (Screen.width * 0.25f));
            }
            return null;
        }

        /// <returns>Vurulacak hedef: kaçırılamayan Hırsız yoksa en yakindeki düşman; düşman kalmadıysa boss.</returns>
        private Transform PickTarget(Enemy[] enemies)
        {
            if (Eye == null) return null;
            var origin = Eye.transform.position;
            Enemy chase = null;
            Enemy nearest = null;
            var nearestDistance = float.MaxValue;

            foreach (var enemy in enemies)
            {
                if (enemy == null) continue;
                if (enemy.Id == _chaseId) chase = enemy;
                var distance = Vector3.Distance(origin, enemy.transform.position);
                if (distance >= nearestDistance) continue;
                nearestDistance = distance;
                nearest = enemy;
            }

            if (chase == null) _chaseId = -1;   // Hırsız gitti: kovalamaca bitti.
            if (chase != null) return chase.transform;
            if (nearest != null) return nearest.transform;

            var boss = Object.FindAnyObjectByType<BossEnemy>();
            return boss != null ? boss.transform : null;
        }

        private void OnDodgeCooldownChanged(DodgeCooldownChanged evt)
        {
            _dodgeReadyAt = Time.time + evt.Remaining;
        }

        private void OnGoldStolen(GoldStolen evt)
        {
            if (evt.Amount <= 0) return;
            Thefts++;
            if (_rng.NextDouble() >= _profile.ChaseThiefChance) return;
            Chases++;
            _chaseId = evt.EnemyId;
        }
    }
}
