using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public struct AIDecision
    {
        public static AIDecision Idle => default;

        public MovementIntent Movement;

        public SkillRequest? Skill;

        public static AIDecision Move(Vector2 direction) => new()
        {
            Movement = new()
            {
                MoveDirection = direction,
            }
        };

        public static AIDecision UseSkill(SkillDefinition skill, SkillContext context) => new()
        {
            Movement = new(),
            Skill = new()
            {
                Skill = skill,
                Context = context,
            }
        };
    }
}
