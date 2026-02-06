using UnityEngine;

namespace MIDIFrogs.CardGame.Core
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
    }
}
