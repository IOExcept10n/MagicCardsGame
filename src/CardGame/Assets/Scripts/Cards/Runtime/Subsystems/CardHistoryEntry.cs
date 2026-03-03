namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Represents a single entry in card play history.
    /// </summary>
    public readonly struct CardHistoryEntry
    {
        /// <summary>
        /// The card instance associated with this history entry.
        /// </summary>
        public readonly CardInstance Card;

        /// <summary>
        /// Time at which the card was played.
        /// <br/>
        /// Value is typically taken from combat context time.
        /// </summary>
        public readonly float Time;

        /// <summary>
        /// Creates a new immutable history entry.
        /// </summary>
        /// <param name="card">Card instance that was played.</param>
        /// <param name="time">Timestamp of play event.</param>
        /// <remarks>
        /// This struct is immutable and intended for value-type storage
        /// inside bounded history collections.
        /// </remarks>
        public CardHistoryEntry(CardInstance card, float time)
        {
            Card = card;
            Time = time;
        }
    }
}