using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    /// <summary>
    /// Interface for all gameplay events.
    /// <br/>
    /// Provides a <see cref="Source"/> and <see cref="Type"/> for event handling systems.
    /// </summary>
    public interface IGameplayEvent
    {
        /// <summary>
        /// GameObject that triggered this event.
        /// </summary>
        GameObject Source { get; }

        /// <summary>
        /// Type of the event.
        /// </summary>
        GameplayEventType Type { get; }
    }

    /// <summary>
    /// Enumeration of all possible gameplay events.
    /// </summary>
    public enum GameplayEventType
    {
        None,
        JumpStarted,
        DashStarted,
        Landed,
        TeleportStarted,
        TeleportEnded,
        DamageTaken,
        Healed,
        EffectApplied,
        EffectRemoved,
        SkillStarted,
        Death,
        CardPlayed,
        CardDiscarded,
        CardCreated,
        CardDestroyed,
        DeckShuffled,
        DeckRefilledFromDiscard,
        ManaSpent,
        ManaRestored,
        DeckRebuilt,
    }
}
