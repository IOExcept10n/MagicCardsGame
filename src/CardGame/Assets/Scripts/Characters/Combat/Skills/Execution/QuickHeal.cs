using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class QuickHeal : InstantSkillBase<QuickHeal>
    {
        public float healAmount = 20f;
        protected override void Perform(SkillContext context)
        {
            if (context.Source.TryGetComponent<Character>(out var character))
            {
                character.Lifecycle.Health.Heal(healAmount);// Heal for a fixed amount (e.g., 20 HP)
            }
        }
    }
}
