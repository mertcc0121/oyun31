using System.Collections.Generic;
using UnityEngine;

namespace LastLantern.Core.Rooms
{
    /// <summary>Madenin seed'li yerleşimi: damar sayısı ve her damarın ızgara hücresi.</summary>
    public sealed class MinePlan
    {
        public readonly List<Vector2Int> Cells = new List<Vector2Int>();
    }

    /// <summary>
    /// Maden mantığı: damarlar dokunuşla dayanıklılık kaybeder, kırılınca ore verir.
    /// Yerleşim (seed, tur, kart) ile belirlenir; aynı girdi aynı madeni verir. Saf C#.
    /// </summary>
    public sealed class MineModel
    {
        private readonly float[] _durability;
        private readonly float _pickPower;

        public int OrePerVein { get; }
        public int VeinCount => _durability.Length;
        public int Broken { get; private set; }
        public int OreMined { get; private set; }
        public bool AllBroken => Broken >= VeinCount;

        public MineModel(int veins, float durability, float pickPower, int orePerVein)
        {
            _durability = new float[Mathf.Max(0, veins)];
            for (var i = 0; i < _durability.Length; i++) _durability[i] = Mathf.Max(0.01f, durability);
            _pickPower = Mathf.Max(0.01f, pickPower);
            OrePerVein = Mathf.Max(0, orePerVein);
        }

        public bool IsBroken(int index)
        {
            return index >= 0 && index < _durability.Length && _durability[index] <= 0f;
        }

        public float Durability(int index)
        {
            return index >= 0 && index < _durability.Length ? _durability[index] : 0f;
        }

        /// <summary>Damara bir dokunuş.</summary>
        /// <returns>Bu dokunuşla damar kırıldıysa kazanılan ore, yoksa 0.</returns>
        public int Hit(int index)
        {
            if (index < 0 || index >= _durability.Length || _durability[index] <= 0f) return 0;

            _durability[index] -= _pickPower;
            if (_durability[index] > 1e-4f) return 0;

            _durability[index] = 0f;
            Broken++;
            OreMined += OrePerVein;
            return OrePerVein;
        }

        public static int OreFor(MineConfig config, int turn)
        {
            return config.orePerVein + Mathf.Max(0, turn) / Mathf.Max(1, config.oreTurnStep);
        }

        public static int TapsPerVein(MineConfig config)
        {
            return Mathf.CeilToInt(config.veinDurability / config.pickPower - 1e-4f);
        }

        public static MinePlan Plan(MineConfig config, int runSeed, int turn, int slot)
        {
            var plan = new MinePlan();
            var random = new System.Random(Run.RunSeeds.Room(runSeed, turn, slot));
            var columns = Mathf.Max(1, config.veinGrid.x);
            var rows = Mathf.Max(1, config.veinGrid.y);
            var cells = new List<Vector2Int>(columns * rows);
            for (var y = 0; y < rows; y++)
            {
                for (var x = 0; x < columns; x++) cells.Add(new Vector2Int(x, y));
            }

            var min = Mathf.Max(1, config.minVeins);
            var max = Mathf.Clamp(config.maxVeins, min, cells.Count);
            var count = Mathf.Min(random.Next(min, max + 1), cells.Count);
            for (var i = cells.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (cells[i], cells[j]) = (cells[j], cells[i]);
            }
            for (var i = 0; i < count; i++) plan.Cells.Add(cells[i]);
            return plan;
        }
    }
}
