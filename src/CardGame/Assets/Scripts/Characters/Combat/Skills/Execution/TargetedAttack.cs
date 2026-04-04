using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class TargetedAttack : InstantSkillBase<TargetedAttack>
    {
        protected override bool CanExecute(SkillContext context) => context.Target.TryGetComponent<IDestructible>(out _);

        protected override void Perform(SkillContext context)
        {
            var destructible = context.Target.GetComponent<IDestructible>();
            destructible.ApplyDamage(new()
            {
                Amount = 15,
                IsCritical = false,
                Source = context.Source.gameObject,
                Type = DamageType.Physical,
            });
            Debug.Log("Dealt 15 damage to selected target");
        }
    }
}
