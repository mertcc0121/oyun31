namespace LastLantern.Core.Run
{
    /// <summary>Sefer seed'inden tur ve oda seed'leri türetir; aynı girdi her zaman aynı seed'i verir.</summary>
    public static class RunSeeds
    {
        public static int Offer(int runSeed, int turn)
        {
            return Mix(runSeed, turn, 0x5bd1e995);
        }

        public static int Room(int runSeed, int turn, int slot)
        {
            return Mix(runSeed, turn * 8 + slot + 1, 0x27d4eb2d);
        }

        private static int Mix(int a, int b, int salt)
        {
            unchecked
            {
                var h = (uint)a * 486187739u ^ (uint)b * 16777619u ^ (uint)salt;
                h ^= h >> 15;
                h *= 0x2c1b3c6du;
                h ^= h >> 12;
                return (int)h;
            }
        }
    }
}
