namespace LastLantern.Core.Run
{
    public enum RoomKind
    {
        Combat,
        Mine,
        Chest,
        Camp,
        Boss
    }

    /// <summary>Teklifteki bir oda kartı. Savaş kartı içeriğinin özetini taşır.</summary>
    public readonly struct RoomOffer
    {
        public readonly RoomKind Kind;
        public readonly int EnemyCount;
        public readonly bool HasElite;

        public RoomOffer(RoomKind kind, int enemyCount, bool hasElite)
        {
            Kind = kind;
            EnemyCount = enemyCount;
            HasElite = hasElite;
        }
    }

    /// <summary>Oda türlerine göre akış kuralları.</summary>
    public static class RoomKindRules
    {
        /// <summary>HP akması bu odada durur mu: kampta durur, boss dahil diğerlerinde sürer.</summary>
        public static bool PausesDrain(RoomKind kind)
        {
            return kind == RoomKind.Camp;
        }
    }
}
