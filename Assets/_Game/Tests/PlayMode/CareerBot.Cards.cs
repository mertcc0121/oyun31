using System.Collections;
using LastLantern.Core.Run;
using UnityEngine;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>CareerBot'un kart seçimi: düşük HP'de güvenli oda, yoksa ağırlıklı rastgele.</summary>
    public sealed partial class CareerBot
    {
        private const float CombatWeight = 50f;
        private const float MineWeight = 25f;
        private const float ChestWeight = 25f;
        private const float RetrySeconds = 0.5f;

        private RoomOffer[] _offers;
        private float _chooseAt;

        private IEnumerator ChooseCard()
        {
            if (_offers == null || Time.time < _chooseAt) yield break;
            var card = BotInput.Find("Canvas/OfferPanel/Card" + ChooseSlot(_offers));
            if (card == null) yield break;
            _chooseAt = Time.time + RetrySeconds;   // Dokunuş tutmazsa yeniden dener.
            yield return BotInput.Tap(BotInput.TapPoint(card));
        }

        private int ChooseSlot(RoomOffer[] offers)
        {
            if (_profile.AlwaysTakeCombat)
            {
                var offeredCombat = IndexOf(offers, RoomKind.Combat);
                if (offeredCombat >= 0) return offeredCombat;
            }

            if (_profile.AlwaysTakeMine)
            {
                var offeredMine = IndexOf(offers, RoomKind.Mine);
                if (offeredMine >= 0) return offeredMine;
            }

            if (LowHealth(_profile.LowHealthForSafeRoom))
            {
                var chest = IndexOf(offers, RoomKind.Chest);
                if (chest >= 0) return chest;
                var mine = IndexOf(offers, RoomKind.Mine);
                if (mine >= 0) return mine;
            }

            var total = 0f;
            foreach (var offer in offers) total += Weight(offer.Kind);
            var roll = _rng.NextDouble() * (total > 0f ? total : 1f);
            for (var i = 0; i < offers.Length; i++)
            {
                roll -= Weight(offers[i].Kind);
                if (roll < 0.0) return i;
            }
            return offers.Length - 1;
        }

        private static float Weight(RoomKind kind)
        {
            switch (kind)
            {
                case RoomKind.Mine: return MineWeight;
                case RoomKind.Chest: return ChestWeight;
                default: return CombatWeight;
            }
        }

        private static int IndexOf(RoomOffer[] offers, RoomKind kind)
        {
            for (var i = 0; i < offers.Length; i++)
            {
                if (offers[i].Kind == kind) return i;
            }
            return -1;
        }
    }
}
