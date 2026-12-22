using System.Collections;
using LastLantern.Core.Rooms;
using LastLantern.Events;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>CareerBot'un maden ve sandık odası davranışı.</summary>
    public sealed partial class CareerBot
    {
        private float _nextVeinTapAt;
        private float _chestTarget = -1f;
        private float _chestNeedle;
        private float _chestPrevious = -1f;

        /// <summary>Maden: en düşük sıradaki kırılmamış damara, saniyede profile kadar dokunur.</summary>
        private IEnumerator Mine()
        {
            if (Time.time < _nextVeinTapAt || Eye == null) yield break;

            // Dokunulabilir damarlardan (üstünde arayüz olmayan) en düşük sıradakini seç. Altında arayüz olan
            // damara (ör. debug paneli) dokunmak sayılmaz; orada beklemek yerine diğerlerine geçilir.
            MineVein vein = null;
            var position = Vector2.zero;
            foreach (var candidate in Object.FindObjectsByType<MineVein>())
            {
                var screen = Eye.WorldToScreenPoint(candidate.transform.position);
                if (BotInput.IsOverUi(screen)) continue;
                if (vein != null && candidate.Index >= vein.Index) continue;
                vein = candidate;
                position = screen;
            }
            if (vein == null) yield break;

            if (_rng.NextDouble() >= _profile.VeinAccuracy) position.y += MissOffsetPixels * 0.5f;   // Kayaya denk gelir.
            _nextVeinTapAt = Time.time + 1f / _profile.VeinTapsPerSecond;
            Taps++;
            yield return BotInput.Tap(position);
        }

        /// <summary>Sandık: önceden seçilen hedeften ibre geçtiği karede ekrana dokunur (tek deneme).</summary>
        private IEnumerator StopNeedle()
        {
            if (_chestTarget < 0f || _chestPrevious < 0f) yield break;
            var low = Mathf.Min(_chestPrevious, _chestNeedle);
            var high = Mathf.Max(_chestPrevious, _chestNeedle);
            _chestPrevious = _chestNeedle;
            if (_chestTarget < low || _chestTarget > high) yield break;

            _chestTarget = -1f;
            var point = new Vector2(Screen.width * 0.5f, Screen.height * 0.45f);
            if (BotInput.IsOverUi(point)) point = new Vector2(Screen.width * 0.3f, Screen.height * 0.6f);
            if (BotInput.IsOverUi(point)) yield break;
            Taps++;
            yield return BotInput.Tap(point);
        }

        private void OnChestStarted(ChestStarted evt)
        {
            // Python modeli: yeni oyuncunun sandığı tutturma olasılığı %55. Bunu veren aralık: yeşil bölge genişliği ÷ başarı oranı.
            var half = evt.GreenWidth * 0.5f / _profile.ChestSuccess;
            var target = evt.ZoneCenter + ((float)_rng.NextDouble() * 2f - 1f) * half;
            _chestTarget = Mathf.Clamp(target, 0.02f, 0.98f);
            _chestPrevious = -1f;
        }

        private void OnChestNeedleMoved(ChestNeedleMoved evt)
        {
            _chestNeedle = evt.Position;
            if (_chestPrevious < 0f) _chestPrevious = evt.Position;
        }
    }
}
