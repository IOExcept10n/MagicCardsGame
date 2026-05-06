using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee.Skills
{
    [Serializable]
    public class BeeAttack : InstantSkillBase<BeeAttack>
    {
        [SerializeField] private float damage;

        protected override void Perform(SkillContext context)
        {
            if (context.Target.TryGetComponent<IDestructible>(out var destructible))
            {
                context.Source.Combat.DealDamage(destructible, damage);
                context.Source.Combat.DealDamage(context.Source, context.Source.Lifecycle.Health.Current);
            }
        }
    }
}
