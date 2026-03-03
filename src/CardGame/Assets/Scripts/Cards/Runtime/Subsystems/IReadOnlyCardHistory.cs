using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Interface for read-only representation of the card play history.
    /// </summary>
    public interface IReadOnlyCardHistory : IEnumerable<CardHistoryEntry>
    {
        /// <summary>
        /// Gets the maximum capacity of the history buffer.
        /// </summary>
        int Capacity { get; }

        /// <summary>
        /// Gets the number of records currently stored in the history.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Gets the last played card or <see langword="null"/> if no cards are played.
        /// </summary>
        CardHistoryEntry? LastCard => GetFromEnd(0);

        /// <summary>
        /// Gets all cards played in last specified seconds.
        /// </summary>
        /// <param name="currentTime">The current time.</param>
        /// <param name="seconds">The time window in seconds.</param>
        /// <returns>A sequence of cards played in last specified seconds.</returns>
        IEnumerable<CardHistoryEntry> GetInLastSeconds(float currentTime, float seconds);

        /// <summary>
        /// Gets the i-th card from the end of the history.
        /// </summary>
        /// <param name="indexFromEnd">The index from the end (0 for the last played).</param>
        /// <returns>The card entry if it exists; otherwise, null.</returns>
        CardHistoryEntry? GetFromEnd(int indexFromEnd);

        /// <summary>
        /// Checks if there are at least the specified number of actions recorded.
        /// </summary>
        /// <param name="amount">The minimum number of actions to check.</param>
        /// <returns>True if at least the specified amount of actions exist; otherwise, false.</returns>
        bool HasAtLeast(int amount);
    }
}