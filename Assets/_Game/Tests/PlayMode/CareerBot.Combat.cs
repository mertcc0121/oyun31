using System.Collections;
using System.Collections.Generic;
using LastLantern.Combat.Enemies;
using LastLantern.Events;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>CareerBot'un savaş odası davranışı: iksir, telegraph'ta kaçınma, düşmana dokunma.</summary>
    public sealed partial class CareerBot
    {
        private readonly Dictionary<int, float> _telegraphStart = new Dictionary<int, float>();
        private readonly HashSet<int> _dodgeDecided = new HashSet<int>();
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
            var dodge = DodgeIfTelegraphing(enemies);
            if (dodge != null)
            {
                Dodges++;
                yield return dodge;
                yield break;
            }

            if (Time.time < _nextTapAt) yield break;
            var target = PickTarget(enemies);
            if (target == null || Eye == null) yield break;

            var position = Eye.WorldToScreenPoint(target.transform.position);
            if (position.z <= 0f) yield break;
            if (_rng.NextDouble() >= _profile.TapAccuracy)
            {
                // Iskalama: düşmanın yanına dokunur.
                var direction = position.x < Screen.width * 0.5f ? 1f : -1f;
                position.x += direction * MissOffsetPixels;
            }

            // Her deneme bekleme süresini başlatır (iskalayan dokunuş da), tıpkı Python modelindeki gibi.
            _nextTapAt = Time.time + _tapCooldown + _profile.ReactSeconds;
            Taps++;
            yield return BotInput.Tap(position);
        }

        /// <returns>Bu karede kaçınılacaksa kaydırma; yoksa null. Kaçınma kararı telegraph başına bir kez verilir.</returns>
        private IEnumerator DodgeIfTelegraphing(Enemy[] enemies)
        {
            foreach (var enemy in enemies)
            {
                if (enemy == null) continue;
                var flash = enemy.GetComponent<EnemyFlash>();
                if (flash == null || !flash.Telegraphing)
                {
                    _telegraphStart.Remove(enemy.Id);
                    _dodgeDecided.Remove(enemy.Id);
                    continue;
                }

                if (!_telegraphStart.TryGetValue(enemy.Id, out var start))
                {
                    _telegraphStart[enemy.Id] = start = Time.time;
                }
                if (_dodgeDecided.Contains(enemy.Id) || Time.time - start < _profile.DodgeLeadSeconds) continue;

                _dodgeDecided.Add(enemy.Id);
                if (_rng.NextDouble() >= _profile.DodgeChance || Time.time < _dodgeReadyAt) continue;

                _dodgeReadyAt = Time.time + 2f;
                var middle = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
                return BotInput.Swipe(middle, middle + Vector2.right * (Screen.width * 0.25f));
            }
            return null;
        }

        /// <returns>Vurulacak düşman: kaçırılamayan Hırsız yoksa en yakındaki.</returns>
        private Enemy PickTarget(Enemy[] enemies)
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
            return chase ?? nearest;
        }

        private void OnDodgeCooldownChanged(DodgeCooldownChanged evt)
        {
            _dodgeReadyAt = Time.time + evt.Remaining;
        }

        private void OnGoldStolen(GoldStolen evt)
        {
            if (evt.Amount > 0 && _rng.NextDouble() < _profile.ChaseThiefChance) _chaseId = evt.EnemyId;
        }
    }
}
