using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    /// <summary>
    /// Immutable structure containing player input data
    /// required to execute a card.
    /// 
    /// Depending on the card targeting mode,
    /// some fields may be null.
    /// </summary>
    public readonly struct CardInputData
    {
        /// <summary>
        /// Target entity selected by the player.
        /// Used when targeting mode requires an entity.
        /// </summary>
        public readonly GameObject Target;

        /// <summary>
        /// Optional world-space destination point.
        /// Used for point or directional targeting modes.
        /// </summary>
        public readonly Vector2? Destination;

        /// <summary>
        /// Creates a new immutable input data container.
        /// </summary>
        /// <param name="target">Selected target entity (may be null).</param>
        /// <param name="destination">
        /// Optional world-space position (may be null).
        /// </param>
        public CardInputData(GameObject target, Vector2? destination)
        {
            Target = target;
            Destination = destination;
        }
    }
}
