using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog
{
    [CreateAssetMenu(menuName = "AI/Characters/Hog AI Params")]
    internal class HogAIParams : AIParams
    {
        public SkillDefinition PrimaryAttackSkill;
        public SkillDefinition ChargeSkill;

        public float AttackDistance = 1.5f;
        public float ChargeDecisionTime = 2f;
        public float ChargeChance = 0.25f;

        public float PatrolDuration = 3f;
        public float ChargeDuration = 3f;
    }
}
