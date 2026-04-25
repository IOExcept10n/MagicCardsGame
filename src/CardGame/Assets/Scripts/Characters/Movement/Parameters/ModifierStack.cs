using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    public class ModifierStack<T> : ModifierStack where T : struct, IMovementStats
    {
        private readonly List<IMovementModifier<T>> modifiers = new();

        public void Add(IMovementModifier<T> modifier)
        {
            modifiers.Add(modifier);
        }

        public void Remove(IMovementModifier<T> modifier)
        {
            modifiers.Remove(modifier);
        }

        public T ApplyAll(T baseStats)
        {
            var stats = baseStats;
            foreach (var modifier in modifiers)
                modifier.Apply(ref stats);

            return stats;
        }

        public bool Contains(IMovementModifier<T> modifier)
        {
            return modifiers.Contains(modifier);
        }
    }

    public class ModifierStack
    {
        public static ModifierStack<T> Create<T>() where T : struct, IMovementStats => new();
    }
}
