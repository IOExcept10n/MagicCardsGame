using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using System;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution
{
    [Serializable]
    public class IncreaseDamageEffect : EffectBase<IncreaseDamageEffect>
    {
        public float damageIncreaseAmount = 100f; // Amount to increase damage by

        private IncreaseDamageModifier modifier;
        public override void OnApply()
        {
            modifier = new IncreaseDamageModifier(this);
            Source.Combat.AddModifier(modifier);

            Debug.Log($"Applied IncreaseDamageEffect to {Source.name}, increasing damage by {damageIncreaseAmount}"); //�� ���������� ������-��
        }

        public override void OnRemove()
        {
            Source.Combat.RemoveModifier(modifier);

            Debug.Log($"Removed IncreaseDamageEffect from {Source.name}, decreasing damage by {this.damageIncreaseAmount}");
        }


        /*private class IncreaseDamageModifier : IDamageModifier
        {
            private readonly IncreaseDamageEffect effect;
            public IncreaseDamageModifier(IncreaseDamageEffect effect)
            {
                this.effect = effect;
            }
            public void Modify(ref DamageContext context)
            {
                if (context.IsTimeBased)
                {
                    context.Amount += effect.damageIncreaseAmount * context.DeltaTime;
                }
                else
                {
                    context.Amount += effect.damageIncreaseAmount;
                }
            }
        }*/

    }

    class IncreaseDamageModifier : IDamageModifier
    {
        private readonly IncreaseDamageEffect effect;
        public IncreaseDamageModifier(IncreaseDamageEffect effect)
        {
            this.effect = effect;
        }

        public void Modify(ref DamageContext context)
        {
            context.Amount += effect.damageIncreaseAmount;
        }
    }
}
