using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>
    /// Nefes düğümü: her tur sonunda HP geri gelir. Seviye 0'da hiçbir şey yapmaz.
    /// </summary>
    public sealed class TurnRegen : MonoBehaviour
    {
        private void OnEnable()
        {
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
        }

        private static void OnRoomCompleted(RoomCompleted evt)
        {
            var regen = RunLoadout.Current?.Stats.RegenPerTurn ?? 0f;
            if (regen > 0f) EventBus.Publish(new HeroHealRequested(regen, false));
        }
    }
}
