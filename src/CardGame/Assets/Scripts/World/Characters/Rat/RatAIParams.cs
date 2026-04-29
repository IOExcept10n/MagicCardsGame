using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat
{
    [CreateAssetMenu(menuName = "AI/Characters/Rat AI Params")]
    public class RatAIParams : AIParams
    {
        public float IdleTime;
        public float PatrolTime;

        public float ShootRadius;
        public float FleeRadius;

        public SkillDefinition AttackSkill;
    }
}
