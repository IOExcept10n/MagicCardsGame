using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution
{
    [Serializable]
    public class Weakness : EffectBase<Weakness>
    {
        [SerializeField] private float damageDecreasePercentage = 0.5f; // Percentage to decrease damage by (e.g., 0.2 for 20%)
        private WeaknessModifier modifier;

        private string targetName;

        public override void OnApply()
        {
            targetName = Target.name;

            modifier = new WeaknessModifier(this);
            Target.Combat.AddModifier(modifier);

            Debug.Log($"Applied Weakness to {targetName}, decreasing damage by {damageDecreasePercentage * 100}%");
        }

        public override void OnRemove()
        {
            if (Target != null)
                Target.Combat.RemoveModifier(modifier);

            Debug.Log($"Removed Weakness from {targetName}, restoring damage by {damageDecreasePercentage * 100}%");
        }

        private class WeaknessModifier : IDamageModifier
        {
            private readonly Weakness effect;
            public WeaknessModifier(Weakness effect)
            {
                this.effect = effect;
            }
            public void Modify(ref DamageContext context)
            {
                float damageDecreaseAmount = context.Amount * effect.damageDecreasePercentage;
                context.Amount -= damageDecreaseAmount;
                /*
                if (context.IsTimeBased)
                {
                    context.Amount -= damageDecreaseAmount * context.DeltaTime;
                }
                else
                {
                    context.Amount -= damageDecreaseAmount;
                }*/
            }
        }
    }
}
