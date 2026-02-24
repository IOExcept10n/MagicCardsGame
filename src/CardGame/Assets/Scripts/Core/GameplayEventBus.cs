using System;
using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public sealed class GameplayEventBus
    {
        private readonly Dictionary<Type, Delegate> _subs = new();

        public void Subscribe<T>(Action<T> cb) where T : IGameplayEvent
        {
            var t = typeof(T);
            if (!_subs.TryGetValue(t, out Delegate list))
                _subs[t] = list = (Action<T>)delegate { };

            _subs[t] = (Action<T>)list + cb;
        }

        public void Unsubscribe<T>(Action<T> cb) where T : IGameplayEvent
        {
            var t = typeof(T);
            if (!_subs.TryGetValue(t, out Delegate list))
                _subs[t] = list = (Action<T>)delegate { };

            _subs[t] = (Action<T>)list - cb;
        }

        public void Publish<T>(T e) where T : IGameplayEvent
        {
            if (_subs.TryGetValue(typeof(T), out var list)) ((Action<T>)list)(e);
        }
    }
}