namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Represents the hand size limits for a card system.
    /// </summary>
    public class CardLimit
    {
        /// <summary>
        /// Base hard limit for hand size (absolute maximum).
        /// </summary>
        public const int BaseHard = 10;

        /// <summary>
        /// Base soft limit for hand size (default recommended maximum).
        /// </summary>
        public const int BaseSoft = 5;

        /// <summary>
        /// Current hard limit. Returns <c>BaseHard</c>.
        /// </summary>
        public int HardLimit => BaseHard;

        /// <summary>
        /// Modifier applied to the soft limit.
        /// <br/>
        /// Can be positive or negative depending on buffs/debuffs.
        /// </summary>
        public int Modifier { get; set; }

        /// <summary>
        /// Current soft limit after applying modifier.
        /// </summary>
        public int SoftLimit => BaseSoft + Modifier;

        /// <summary>
        /// Determines if a card can be drawn given the current hand size.
        /// </summary>
        /// <param name="currentHandSize">Number of cards currently in hand.</param>
        /// <returns>True if current hand size is less than soft limit; otherwise false.</returns>
        public bool CanDraw(int currentHandSize) => currentHandSize < SoftLimit;

        /// <summary>
        /// Checks if the hand size exceeds the hard limit.
        /// </summary>
        /// <param name="currentHandSize">Number of cards currently in hand.</param>
        /// <returns>True if current hand size is greater than hard limit; otherwise false.</returns>
        public bool ExceedsHardLimit(int currentHandSize) => currentHandSize > HardLimit;
    }
}