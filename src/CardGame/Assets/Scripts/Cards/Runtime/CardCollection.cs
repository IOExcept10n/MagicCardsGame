using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    public class CardCollection : ObservableCollection<CardInstance>, ICardCollection
    {
        public IReadOnlyList<CardInstance> Cards => (IReadOnlyList<CardInstance>)Items;

        public IEnumerable<CardInstance> Find(Func<CardInstance, bool> predicate) => Items.Where(predicate);

        public CardInstance FindFirst(Func<CardInstance, bool> predicate) => Items.FirstOrDefault(predicate);

        public List<CardInstance> RemoveAll(Func<CardInstance, bool> predicate)
        {
            List<CardInstance> toRemove = new();
            for (int i = Items.Count - 1; i >= 0; i--)
            {
                if (predicate(Items[i]))
                {
                    toRemove.Add(Items[i]);
                    RemoveAt(i);
                }
            }
            return toRemove;
        }

        public CardInstance RemoveFirst(Func<CardInstance, bool> predicate)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (predicate(Items[i]))
                {
                    var item = Items[i];
                    Items.RemoveAt(i);
                    return item;
                }
            }
            return null;
        }

        public bool TryDestroyCard(CardInstance card, Character owner)
        {
            if (!Remove(card))
                return true;

            owner.Events.Publish<CardDestroyedEvent>(new(owner.gameObject, card));
            return true;
        }

        public virtual void SpawnCard(CardInstance card, CardSystem cardSystem, Character owner)
        {
            Add(card);
            owner.Events.Publish<CardCreatedEvent>(new(owner.gameObject, card));
        }
    }
}
