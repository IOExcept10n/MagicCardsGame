using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Beedom
{
    [CreateAssetMenu(menuName = "AI/Characters/Beedom AI Params")]
    public class BeedomAIParams : AIParams
    {
        public SkillDefinition SpawnSkill;
    }
}
