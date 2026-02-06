using MIDIFrogs.CardGame.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Events
{
    public readonly struct SkillStartedEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public SkillDefinition Skill { get; }

        public GameplayEventType Type => GameplayEventType.SkillStarted;

        public SkillStartedEvent(GameObject source, SkillDefinition skill)
        {
            Source = source;
            Skill = skill;
        }
    }
}
