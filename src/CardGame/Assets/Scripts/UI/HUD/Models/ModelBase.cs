using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models
{
    internal abstract class ModelBase : IDisposable
    {
        protected readonly List<Action> unsubscribeActions = new();
        protected readonly Character character;

        protected GameplayEventBus Events => character.Events;

        protected ModelBase(Character character)
        {
            this.character = character;
        }

        protected void Subscribe<T>(Action<T> handler) where T : IGameplayEvent
        {
            Events.Subscribe(handler);
            unsubscribeActions.Add(() => Events.Unsubscribe(handler));
        }

        public event Action OnChanged;

        protected virtual void OnValueChanged()
        {
            OnChanged?.Invoke();
        }

        public virtual void Dispose()
        {
            foreach (var unsub in unsubscribeActions)
                unsub();

            unsubscribeActions.Clear();
        }
    }
}
