using System.Collections.Generic;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Yağ şişelerinin seed'li yerleşimi. Saf C#; denge simülasyonu da kullanır.</summary>
    public static class BottlePlacement
    {
        /// <returns>Şişelerin koridor boyunca z konumları, yerleştirme sırasıyla.</returns>
        public static List<float> Plan(CorridorConfig config, int seed)
        {
            var result = new List<float>();
            var first = Mathf.Clamp(config.bottleFreeStartRooms, 0, config.roomCount);
            var candidates = config.roomCount - first;
            var count = Mathf.Min(config.bottleCount, candidates);
            if (count <= 0) return result;

            var random = new System.Random(seed);
            var rooms = new int[candidates];
            for (var i = 0; i < candidates; i++) rooms[i] = first + i;

            // Fisher–Yates: ilk 'count' eleman, birbirinden farklı rastgele odalardır.
            for (var i = 0; i < count; i++)
            {
                var j = i + random.Next(candidates - i);
                (rooms[i], rooms[j]) = (rooms[j], rooms[i]);
            }

            for (var i = 0; i < count; i++)
            {
                result.Add((rooms[i] + (float)random.NextDouble()) * config.roomLength);
            }
            return result;
        }
    }
}
