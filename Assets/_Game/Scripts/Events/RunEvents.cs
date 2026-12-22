using LastLantern.Core.Run;

namespace LastLantern.Events
{
    /// <summary>Yeni tur başladı. Turn 1'den başlar.</summary>
    public readonly struct TurnStarted
    {
        public readonly int Turn;
        public readonly int TurnCount;

        public TurnStarted(int turn, int turnCount)
        {
            Turn = turn;
            TurnCount = turnCount;
        }
    }

    /// <summary>Bu turun oda seçenekleri gösterilmeli.</summary>
    public readonly struct OfferShown
    {
        public readonly int Turn;
        public readonly RoomOffer[] Offers;

        public OfferShown(int turn, RoomOffer[] offers)
        {
            Turn = turn;
            Offers = offers;
        }
    }

    /// <summary>Oyuncu bir oda kartına dokundu.</summary>
    public readonly struct RoomChosen
    {
        public readonly int Turn;
        public readonly int Slot;

        public RoomChosen(int turn, int slot)
        {
            Turn = turn;
            Slot = slot;
        }
    }

    /// <summary>Kahraman odaya doğru yürümeye başlasın.</summary>
    public readonly struct WalkRequested
    {
        /// <summary>Gidilen oda (arka plan için).</summary>
        public readonly RoomKind Kind;

        public WalkRequested(RoomKind kind)
        {
            Kind = kind;
        }
    }

    /// <summary>Kahraman odaya vardı.</summary>
    public readonly struct WalkFinished
    {
    }

    /// <summary>
    /// Oda başladı. Slot, teklifteki kart sırasıdır (kamp ve boss için -1).
    /// RunSeed ile Turn ve Slot, oda içeriğini seed'li üretmek için yeterlidir.
    /// </summary>
    public readonly struct RoomEntered
    {
        public readonly int Turn;
        public readonly RoomKind Kind;
        public readonly int Slot;
        public readonly int RunSeed;

        public RoomEntered(int turn, RoomKind kind, int slot, int runSeed)
        {
            Turn = turn;
            Kind = kind;
            Slot = slot;
            RunSeed = runSeed;
        }
    }

    /// <summary>Ekranın ortasında kısa bir bilgi yazısı gösterilsin.</summary>
    public readonly struct BannerRequested
    {
        public readonly string Text;
        public readonly float Seconds;

        public BannerRequested(string text, float seconds)
        {
            Text = text;
            Seconds = seconds;
        }
    }

    /// <summary>Oda bitti; sıradaki tura geçilir.</summary>
    public readonly struct RoomCompleted
    {
        public readonly int Turn;

        public RoomCompleted(int turn)
        {
            Turn = turn;
        }
    }

    /// <summary>Oyuncu seferi duraklatmak ya da sürdürmek istiyor.</summary>
    public readonly struct RunPauseRequested
    {
        public readonly bool Paused;

        public RunPauseRequested(bool paused)
        {
            Paused = paused;
        }
    }

    /// <summary>Sefer duraklatıldı ya da sürüyor (düğmeyle ya da uygulama arka plana alınınca).</summary>
    public readonly struct RunPauseChanged
    {
        public readonly bool Paused;

        public RunPauseChanged(bool paused)
        {
            Paused = paused;
        }
    }

    /// <summary>Oyuncu seferi bitirmek istiyor; ölümle aynı yol, ama yükseltme garantisi işlemez.</summary>
    public readonly struct RunAbandonRequested
    {
    }

    /// <summary>Uygulama arka plana alınıyor ya da kapanıyor: o ana kadarki kazanç diske yazılsın.</summary>
    public readonly struct RunCheckpointRequested
    {
    }

    /// <summary>Sefer bitti. Abandoned: ölüm ya da zafer değil, oyuncu "Seferi bitir" dedi.</summary>
    public readonly struct RunEnded
    {
        public readonly bool Victory;
        public readonly int Turn;
        public readonly bool Abandoned;

        public RunEnded(bool victory, int turn, bool abandoned = false)
        {
            Victory = victory;
            Turn = turn;
            Abandoned = abandoned;
        }
    }
}
