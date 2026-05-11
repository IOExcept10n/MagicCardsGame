using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow
{
    [CreateAssetMenu(menuName = "AI/Characters/Crow AI Params")]
    internal class CrowAIParams : AIParams
    {
        public float PatrolDuration;

        public float AttackRadius;

        public float DirectionChangeInterval = 3f;

        public SkillDefinition AttackSkill;

        public SkillDefinition DiveSkill;

        public float DiveDecisionInterval = 2f;

        [Range(0f, 1f)]
        public float DiveChance = 0.35f;

        public float DiveChargeDuration = 1f;

        public float DiveDuration = 1f;
    }
}
