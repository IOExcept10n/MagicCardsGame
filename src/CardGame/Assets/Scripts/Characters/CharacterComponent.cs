using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    /// <summary>
    /// Base class for components that belong to a <see cref="Character"/>.
    /// <br/>
    /// Provides easy access to the character instance and a helper method to broadcast gameplay events.
    /// </summary>
    public abstract class CharacterComponent : MonoBehaviour
    {
        private Character character;
        private CharacterContext characterContext;

        /// <summary>
        /// Reference to the owning <see cref="Character"/> instance.
        /// </summary>
        protected Character Character => character;

        /// <summary>
        /// Reference to shared character context that provides access to other characters in game world and other global features.
        /// </summary>
        protected CharacterContext CharacterContext => characterContext;

        /// <summary>
        /// Initializes component for specified character instance.
        /// </summary>
        /// <param name="character">An instance of the character that is being initialized</param>
        public virtual void Initialize(Character character)
        {
            this.character = character;
            characterContext = character.CharacterContext;
        }

        /// <summary>
        /// Broadcasts a gameplay event through the character's event system.
        /// </summary>
        /// <typeparam name="T">Type of the gameplay event.</typeparam>
        /// <param name="eventInfo">Event data to publish.</param>
        protected void BroadcastEvent<T>(T eventInfo) where T : IGameplayEvent
            => Character.Events.Publish(eventInfo);
    }
}
