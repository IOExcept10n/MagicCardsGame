using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee
{
    [CreateAssetMenu(menuName = "AI/Characters/Bee AI Params")]
    public class BeeAIParams : AIParams
    {
        public float PatrolDuration;

        public float AttackRadius;

        public SkillDefinition AttackSkill;
    }
}
