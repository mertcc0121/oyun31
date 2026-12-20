using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace LastLantern.Events
{
    /// <summary>
    /// Sistemler arası tek iletişim kanalı. Olaylar struct'tır; yayın sırasında bellek ayrılmaz.
    /// Statik abone listesi Play Mode girişinde ResetOnPlay ile açıkça temizlenir.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> Handlers = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) return;
            Handlers.TryGetValue(typeof(T), out var existing);
            Handlers[typeof(T)] = Delegate.Combine(existing, handler);
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null || !Handlers.TryGetValue(typeof(T), out var existing)) return;
            var remaining = Delegate.Remove(existing, handler);
            if (remaining == null) Handlers.Remove(typeof(T));
            else Handlers[typeof(T)] = remaining;
        }

        public static void Publish<T>(T evt) where T : struct
        {
            if (Handlers.TryGetValue(typeof(T), out var handler))
            {
                ((Action<T>)handler).Invoke(evt);
            }
        }

        public static void Clear()
        {
            Handlers.Clear();
        }

        // Domain reload kapalıyken önceki Play Mode oturumunun aboneleri kalmasın.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            Clear();
        }
    }
}
