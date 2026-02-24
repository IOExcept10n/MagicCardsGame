using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public interface IGameplayEvent
    {
        GameObject Source { get; }

        GameplayEventType Type { get; }
    }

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
        SkillStarted,
        Death,
        CardPlayed,
        CardDiscarded,
        CardCreated,
        CardDestroyed,
        DeckShuffled,
        DeckRefilledFromDiscard,
    }
}
