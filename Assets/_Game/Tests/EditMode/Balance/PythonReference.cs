namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Python denge modelinin (tools/sim/roguelite_sim.py) referans sayıları: 2000 seed × ilk 10 sefer
    /// (2026-12-22). C# simülasyonuyla aynı akış varsayımları altında karşılaştırılır.
    /// 200 seedde küçük ore ortalamaları (2. sefer: 0,4 ore; yalnızca ölmek üzere olanların girdiği madenlerden)
    /// %20 oynadığı için 2000 seed alınır.
    /// </summary>
    internal static class PythonReference
    {
        public const int Seeds = 2000;
        public const int Runs = 10;

        // Her satır bir sefer: ulaşılan tur, gold (sefer + tur ödülü), ore; ardından yalnızca karşılaştırma
        // tablosu için girilen maden, açılan sandık, maden ore, sandık ore, tur ≥ 10'da girilen maden, kazma gücü.
        public static readonly float[][] New =
        {
            new[] { 1.9960f, 15.4990f, 0.0000f, 0.0000f, 0.0000f, 0.0000f, 0.0000f, 0.0000f, 3.0000f },  // 1. sefer
            new[] { 2.3690f, 18.8790f, 0.3960f, 0.1210f, 0.0000f, 0.3960f, 0.0000f, 0.0000f, 3.0000f },  // 2. sefer
            new[] { 3.0000f, 23.5660f, 1.5320f, 0.4645f, 0.0000f, 1.5320f, 0.0000f, 0.0000f, 3.0000f },  // 3. sefer
            new[] { 3.9770f, 33.9835f, 1.8080f, 0.5230f, 0.1515f, 1.7475f, 0.0605f, 0.0015f, 3.0000f },  // 4. sefer
            new[] { 5.5055f, 51.9290f, 2.8555f, 0.7850f, 0.5900f, 2.6225f, 0.2330f, 0.0090f, 3.0035f },  // 5. sefer
            new[] { 6.4795f, 67.7445f, 3.4715f, 0.8520f, 0.8400f, 3.0725f, 0.3990f, 0.0185f, 3.3155f },  // 6. sefer
            new[] { 7.9250f, 86.8425f, 5.3925f, 1.1080f, 1.2375f, 4.7605f, 0.6320f, 0.1245f, 3.9590f },  // 7. sefer
            new[] { 9.1120f, 106.1080f, 6.4715f, 1.2270f, 1.5725f, 5.6925f, 0.7790f, 0.2325f, 4.0495f },  // 8. sefer
            new[] { 9.7740f, 116.0605f, 7.4035f, 1.3165f, 1.6780f, 6.3840f, 1.0195f, 0.3195f, 4.3690f },  // 9. sefer
            new[] { 10.1210f, 122.9890f, 7.7620f, 1.3650f, 1.6390f, 6.7835f, 0.9785f, 0.3825f, 4.8140f },  // 10. sefer
        };

        public static readonly float[][] Skilled =
        {
            new[] { 2.6860f, 21.4820f, 0.0000f, 0.0000f, 0.0000f, 0.0000f, 0.0000f, 0.0000f, 3.0000f },  // 1. sefer
            new[] { 3.9045f, 31.4885f, 3.4195f, 0.8435f, 0.0860f, 3.3700f, 0.0495f, 0.0005f, 3.0000f },  // 2. sefer
            new[] { 5.1895f, 46.7375f, 4.5970f, 1.0810f, 0.4820f, 4.3275f, 0.2695f, 0.0065f, 3.0000f },  // 3. sefer
            new[] { 7.6000f, 81.6330f, 6.0235f, 1.2265f, 1.4575f, 5.0640f, 0.9595f, 0.0455f, 3.0305f },  // 4. sefer
            new[] { 9.0910f, 106.6350f, 7.9305f, 1.4520f, 1.8920f, 6.5220f, 1.4085f, 0.1740f, 3.5510f },  // 5. sefer
            new[] { 10.5295f, 132.6150f, 10.1665f, 1.6625f, 2.2390f, 8.3835f, 1.7830f, 0.4315f, 4.0225f },  // 6. sefer
            new[] { 11.2165f, 148.7885f, 11.7765f, 1.7965f, 2.4485f, 9.6165f, 2.1600f, 0.6120f, 4.3905f },  // 7. sefer
            new[] { 11.7210f, 160.6320f, 12.2985f, 1.8060f, 2.3735f, 10.1260f, 2.1725f, 0.7255f, 4.9445f },  // 8. sefer
            new[] { 12.2225f, 177.5605f, 12.3460f, 1.7005f, 2.2225f, 10.2500f, 2.0960f, 0.8405f, 5.2595f },  // 9. sefer
            new[] { 12.7680f, 193.4085f, 13.1175f, 1.7370f, 2.1795f, 10.9350f, 2.1825f, 0.9525f, 5.7015f },  // 10. sefer
        };

        public static float[][] For(BalancePlayer player)
        {
            return player.Name == BalancePlayer.Skilled.Name ? Skilled : New;
        }
    }
}
