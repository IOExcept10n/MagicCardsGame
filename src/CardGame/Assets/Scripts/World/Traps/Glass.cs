using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Traps
{
    public class Glass : TrapBase
    {
        [SerializeField] private float damageOnHit;

        protected override void OnActivate(Character target) => target.Lifecycle.Health.ApplyDamage(new()
        {
            Source = gameObject,
            Amount = damageOnHit,
            Target = target.Lifecycle.Health,
            Type = Scripts.Characters.Combat.Damage.DamageType.Physical,
        });
    }
}
