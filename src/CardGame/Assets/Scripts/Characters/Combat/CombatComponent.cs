using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;
namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    /// <summary>
    /// Represents a component for character combat info. It allows to control character combat options.
    /// </summary>
    public class CombatComponent : CharacterComponent
    {
        private readonly List<IDamageModifier> modifiers = new();

        public void AddModifier(IDamageModifier modifier)
        {
            if (!modifiers.Contains(modifier))
                modifiers.Add(modifier);
        }

        public bool RemoveModifier(IDamageModifier modifier)
            => modifiers.Remove(modifier);

        public void DealDamage(IDestructible target, DamageContext context)
        {
            context.Source = Character.gameObject;
            context.Target = target;

            foreach (var modifier in modifiers)
                modifier.Modify(ref context);

            target.ApplyDamage(context);

            Debug.Log($"Dealt {context.Amount} damage");
        }

        public bool HasModifier<T>() where T : IDamageModifier
        {
            foreach (var modifier in modifiers)
            {
                if (modifier is T)
                    return true;
            }
            return false;
        }

        public void DealDamage(Character target, DamageContext context)
            => DealDamage(target.Lifecycle.Health, context);

        public void DealDamage(IDestructible target, float damage, DamageType type = DamageType.Physical)
            => DealDamage(target, new()
            {
                Amount = damage,
                Type = type,
            });

        public void DealDamage(Character target, float damage, DamageType type = DamageType.Physical)
            => DealDamage(target.Lifecycle.Health, new()
            {
                Amount = damage,
                Type = type,
            });
    }
}
