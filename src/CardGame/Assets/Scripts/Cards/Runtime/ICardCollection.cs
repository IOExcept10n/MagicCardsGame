using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    /// <summary>
    /// Represents a runtime container of <see cref="CardInstance"/> objects.
    /// 
    /// Provides querying, mutation, and lifecycle operations
    /// for card management systems such as:
    /// <list type="bullet">
    /// <item>Deck</item>
    /// <item>Hand</item>
    /// <item>Discard pile</item>
    /// </list>
    /// </summary>
    public interface ICardCollection
    {
        /// <summary>
        /// Read-only view of all cards currently stored in the collection.
        /// </summary>
        IReadOnlyList<CardInstance> Cards { get; }

        /// <summary>
        /// Returns all cards matching the given predicate.
        /// </summary>
        /// <param name="predicate">Filtering condition.</param>
        IEnumerable<CardInstance> Find(Func<CardInstance, bool> predicate);

        /// <summary>
        /// Returns the first card matching the given predicate,
        /// or null if none match.
        /// </summary>
        /// <param name="predicate">Filtering condition.</param>
        CardInstance FindFirst(Func<CardInstance, bool> predicate);

        /// <summary>
        /// Removes and returns the first card matching the predicate.
        /// Returns null if none match.
        /// </summary>
        /// <param name="predicate">Filtering condition.</param>
        CardInstance RemoveFirst(Func<CardInstance, bool> predicate);

        /// <summary>
        /// Removes and returns all cards matching the predicate.
        /// </summary>
        /// <param name="predicate">Filtering condition.</param>
        List<CardInstance> RemoveAll(Func<CardInstance, bool> predicate);

        /// <summary>
        /// Attempts to destroy the specified card.
        /// 
        /// This typically removes the card from the collection
        /// and publishes a destruction event.
        /// </summary>
        /// <param name="card">Card to destroy.</param>
        /// <param name="owner">Character that owns this collection.</param>
        /// <returns>
        /// True if the card was destroyed successfully; otherwise false.
        /// </returns>
        bool TryDestroyCard(CardInstance card, Character owner);

        /// <summary>
        /// Spawns (adds) a card into the collection
        /// and publishes a creation event.
        /// </summary>
        /// <param name="card">Card to add.</param>
        /// <param name="cardSystem">Owning card system.</param>
        /// <param name="owner">Character that owns this collection.</param>
        void SpawnCard(CardInstance card, CardSystem cardSystem, Character owner);
    }
}
