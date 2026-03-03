namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Interface for a custom rule that can block the play of a card.
    /// <br/><br/>
    /// Implementations allow adding flexible blocking conditions to <see cref="CardBlocker"/>.
    /// </summary>
    public interface ICardBlockRule
    {
        /// <summary>
        /// Determines whether the specified card execution context allows the card to be played.
        /// </summary>
        /// <param name="ctx">The card execution context.</param>
        /// <returns>True if the card is allowed to be played; otherwise false.</returns>
        /// <remarks>
        /// This method is invoked by <see cref="CardBlocker"/> during its <see cref="CardBlocker.CanPlay"/> evaluation.
        /// </remarks>
        bool CanPlay(CardExecutionContext ctx);
    }
}
