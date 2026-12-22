using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Kenarları birleşen (döşenebilir) sis dokusu üretir: birkaç katlı değer gürültüsü, az basamaklı alfa.</summary>
    public static class FogTexture
    {
        public static Texture2D Create(RoomVisualConfig config)
        {
            var size = config.fogTextureSize;
            var texture = new Texture2D(size, size, TextureFormat.R8, false)
            {
                name = "env_fog_generated",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                hideFlags = HideFlags.HideAndDontSave
            };
            var pixels = Pixels(size, config.fogCells, config.fogOctaves, config.fogSteps, config.fogSeed);
            texture.SetPixelData(pixels, 0);
            texture.Apply(false, true);
            return texture;
        }

        public static byte[] Pixels(int size, int cells, int octaves, int steps, int seed)
        {
            var values = new float[size * size];
            float min = float.MaxValue, max = float.MinValue;
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    float value = 0f, amplitude = 1f;
                    var frequency = cells;
                    for (var octave = 0; octave < octaves; octave++)
                    {
                        value += amplitude * Noise((float)x / size * frequency, (float)y / size * frequency, frequency, seed + octave);
                        amplitude *= 0.5f;
                        frequency *= 2;
                    }
                    values[y * size + x] = value;
                    min = Mathf.Min(min, value);
                    max = Mathf.Max(max, value);
                }
            }

            var pixels = new byte[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                var normalized = Mathf.InverseLerp(min, max, values[i]);
                pixels[i] = (byte)Mathf.RoundToInt(Mathf.Round(normalized * (steps - 1)) / (steps - 1) * 255f);
            }
            return pixels;
        }

        private static float Noise(float x, float y, int period, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float tx = Mathf.SmoothStep(0f, 1f, x - x0), ty = Mathf.SmoothStep(0f, 1f, y - y0);
            int x1 = (x0 + 1) % period, y1 = (y0 + 1) % period;
            x0 %= period;
            y0 %= period;
            var bottom = Mathf.Lerp(Hash(x0, y0, seed), Hash(x1, y0, seed), tx);
            var top = Mathf.Lerp(Hash(x0, y1, seed), Hash(x1, y1, seed), tx);
            return Mathf.Lerp(bottom, top, ty);
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                var h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }
    }
}
