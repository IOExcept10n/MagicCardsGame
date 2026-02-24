using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    public interface ICardCollection
    {
        IReadOnlyList<CardInstance> Cards { get; }

        IEnumerable<CardInstance> Find(Func<CardInstance, bool> predicate);

        CardInstance FindFirst(Func<CardInstance, bool> predicate);

        CardInstance RemoveFirst(Func<CardInstance, bool> predicate);

        List<CardInstance> RemoveAll(Func<CardInstance, bool> predicate);
        bool TryDestroyCard(CardInstance card, Character owner);
        void SpawnCard(CardInstance card, CardSystem cardSystem, Character owner);
    }
}
