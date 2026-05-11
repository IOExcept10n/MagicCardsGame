using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Traps
{
    public class AbyssTrap : TrapBase
    {
        protected override void OnActivate(Character target)
        {
            if (target.Lifecycle == null || !target.Lifecycle.IsAlive) return;

            target.Lifecycle.Health.ApplyDamage(new DamageContext
            {
                Source = gameObject,
                Target = target.Lifecycle.Health,
                Amount = float.MaxValue,
                Type = DamageType.Physical,
            });
        }
    }
}
