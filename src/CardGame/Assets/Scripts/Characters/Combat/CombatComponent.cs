using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    /// <summary>
    /// Represents a component for character combat info. It allows to control character combat options.
    /// </summary>
    public class CombatComponent : CharacterComponent
    {
        private readonly List<IDamageModifier> modifiers = new();

        public void DealDamage(IDestructible target, DamageContext context)
        {
            context.Source = Character.gameObject;
            context.Target = target;

            foreach (var modifier in modifiers)
                modifier.Modify(ref context);

            target.ApplyDamage(context);
        }
    }
}
