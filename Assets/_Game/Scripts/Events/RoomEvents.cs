using LastLantern.Core.Rooms;
using UnityEngine;

namespace LastLantern.Events
{
    /// <summary>Ekrana arayüz dışında bir yere dokunuldu (sandık ibresi bunu dinler).</summary>
    public readonly struct ScreenTapped
    {
        public readonly Vector2 Position;

        public ScreenTapped(Vector2 position)
        {
            Position = position;
        }
    }

    /// <summary>Madendeki bir damara dokunuldu. Tık bekleme süresine tabi değildir.</summary>
    public readonly struct VeinTapRequested
    {
        public readonly int Index;

        public VeinTapRequested(int index)
        {
            Index = index;
        }
    }

    /// <summary>Süreli odanın (maden) kalan süresi. Remaining 0 olunca gösterge gizlenir.</summary>
    public readonly struct RoomTimerChanged
    {
        public readonly float Remaining;
        public readonly float Total;

        public RoomTimerChanged(float remaining, float total)
        {
            Remaining = remaining;
            Total = total;
        }
    }

    /// <summary>Sandık mini oyunu başladı: yeşil ve mükemmel bölgeler (0–1 yay üzerinde).</summary>
    public readonly struct ChestStarted
    {
        public readonly float ZoneCenter;
        public readonly float GreenWidth;
        public readonly float PerfectWidth;

        public ChestStarted(float zoneCenter, float greenWidth, float perfectWidth)
        {
            ZoneCenter = zoneCenter;
            GreenWidth = greenWidth;
            PerfectWidth = perfectWidth;
        }
    }

    /// <summary>Sandık ibresinin konumu (0–1).</summary>
    public readonly struct ChestNeedleMoved
    {
        public readonly float Position;

        public ChestNeedleMoved(float position)
        {
            Position = position;
        }
    }

    /// <summary>İbre durduruldu; sonuç ve verilen ödül.</summary>
    public readonly struct ChestResolved
    {
        public readonly ChestResult Result;
        public readonly ChestRewardKind Kind;
        public readonly int Amount;

        public ChestResolved(ChestResult result, ChestRewardKind kind, int amount)
        {
            Result = result;
            Kind = kind;
            Amount = amount;
        }
    }
}
