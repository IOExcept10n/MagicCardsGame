using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// A circular buffer to store the history of card actions.
    /// </summary>
    public class CardHistory : IReadOnlyCardHistory
    {
        private readonly CardHistoryEntry[] buffer;

        private int head;   // index of the next entry
        private int count;  // number of actual entries

        /// <summary>
        /// Gets the maximum capacity of the history buffer.
        /// </summary>
        public int Capacity => buffer.Length;

        /// <summary>
        /// Gets the number of records currently stored in the history.
        /// </summary>
        public int Count => count;

        /// <summary>
        /// Initializes a new instance of the <see cref="CardHistory"/> class with a specified capacity.
        /// </summary>
        /// <param name="capacity">The maximum number of entries in the history. Must be greater than 0.</param>
        /// <exception cref="ArgumentException">Thrown when capacity is less than or equal to zero.</exception>
        public CardHistory(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be > 0");

            buffer = new CardHistoryEntry[capacity];
            head = 0;
            count = 0;
        }

        /// <summary>
        /// Adds a card to the history.
        /// </summary>
        /// <param name="card">The card to add to the history.</param>
        /// <param name="time">The time when the card was played (e.g., Time.time).</param>
        public void Add(CardInstance card, float time)
        {
            buffer[head] = new CardHistoryEntry(card, time);

            head = (head + 1) % buffer.Length;

            if (count < buffer.Length)
                count++;
        }

        /// <summary>
        /// Gets the i-th card from the end of the history.
        /// </summary>
        /// <param name="indexFromEnd">The index from the end (0 for the last played).</param>
        /// <returns>The card entry if it exists; otherwise, null.</returns>
        public CardHistoryEntry? GetFromEnd(int indexFromEnd)
        {
            if (indexFromEnd < 0 || indexFromEnd >= count)
                return null;

            int index = head - 1 - indexFromEnd;

            while (index < 0) index += buffer.Length;

            return buffer[index];
        }

        /// <summary>
        /// Gets all cards played in last specified seconds.
        /// </summary>
        /// <param name="currentTime">The current time.</param>
        /// <param name="seconds">The time window in seconds.</param>
        /// <returns>A sequence of cards played in last specified seconds.</returns>
        public IEnumerable<CardHistoryEntry> GetInLastSeconds(float currentTime, float seconds)
        {
            float threshold = currentTime - seconds;
            
            int checkedCount = 0;
            int index = head - 1;

            if (index < 0)
                index += buffer.Length;

            while (checkedCount < count)
            {
                var entry = buffer[index];

                if (entry.Time < threshold)
                    yield break;

                yield return entry;

                index--;
                if (index < 0)
                    index += buffer.Length;

                checkedCount++;
            }
        }

        /// <summary>
        /// Clears the history buffer.
        /// </summary>
        public void Clear()
        {
            Array.Clear(buffer, 0, buffer.Length);
            head = 0;
            count = 0;
        }

        /// <summary>
        /// Checks if there are at least the specified number of actions recorded.
        /// </summary>
        /// <param name="amount">The minimum number of actions to check.</param>
        /// <returns>True if at least the specified amount of actions exist; otherwise, false.</returns>
        public bool HasAtLeast(int amount) => count >= amount;

        // =============================
        // IEnumerable implementation
        // Enumerates from newest to oldest
        // =============================

        /// <summary>
        /// Gets an enumerator that iterates through the card history.
        /// </summary>
        /// <returns>An enumerator for the card history entries.</returns>
        public IEnumerator<CardHistoryEntry> GetEnumerator()
        {
            int checkedCount = 0;
            int index = head - 1;

            if (index < 0)
                index += buffer.Length;

            while (checkedCount < count)
            {
                yield return buffer[index];

                index--;
                if (index < 0)
                    index += buffer.Length;

                checkedCount++;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
            => GetEnumerator();
    }
}
