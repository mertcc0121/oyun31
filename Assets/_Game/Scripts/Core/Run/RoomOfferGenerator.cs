using System.Collections.Generic;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Bir turun oda tekliflerini seed'li üretir: ilk kart Savaş, kalanlar ağırlıkla çekilir,
    /// Maden sınırı aşılmaz, henüz açılmamış oda tipleri çekilmez, kartlar karıştırılır. Savaş kartlarına içerik özeti eklenir. Saf C#.
    /// </summary>
    public static class RoomOfferGenerator
    {
        public static RoomOffer[] Generate(RunConfig run, CombatScalingConfig scaling, int runSeed, int turn)
        {
            var kinds = Kinds(run, runSeed, turn);
            var offers = new RoomOffer[kinds.Count];
            for (var slot = 0; slot < kinds.Count; slot++)
            {
                if (kinds[slot] != RoomKind.Combat)
                {
                    offers[slot] = new RoomOffer(kinds[slot], 0, false);
                    continue;
                }

                var plan = RoomSpawnPlanner.Plan(scaling, runSeed, turn, slot);
                offers[slot] = new RoomOffer(RoomKind.Combat, plan.Spawns.Count, plan.HasElite);
            }
            return offers;
        }

        public static List<RoomKind> Kinds(RunConfig run, int runSeed, int turn)
        {
            var random = new System.Random(RunSeeds.Offer(runSeed, turn));
            var count = run.cardCount < 1 ? 1 : run.cardCount;
            var kinds = new List<RoomKind>(count) { RoomKind.Combat };
            var mines = 0;

            while (kinds.Count < count)
            {
                var mineWeight = mines < run.maxMinesPerOffer && turn >= run.mineFromTurn ? run.mineWeight : 0f;
                var chestWeight = turn >= run.chestFromTurn ? run.chestWeight : 0f;
                var total = run.combatWeight + mineWeight + chestWeight;
                var kind = RoomKind.Combat;
                if (total > 0f)
                {
                    var roll = random.NextDouble() * total;
                    if (roll >= run.combatWeight)
                    {
                        kind = roll < run.combatWeight + mineWeight ? RoomKind.Mine : RoomKind.Chest;
                    }
                }

                if (kind == RoomKind.Mine) mines++;
                kinds.Add(kind);
            }

            for (var i = kinds.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (kinds[i], kinds[j]) = (kinds[j], kinds[i]);
            }
            return kinds;
        }
    }
}
