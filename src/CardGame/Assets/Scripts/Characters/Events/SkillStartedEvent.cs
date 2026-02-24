using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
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
