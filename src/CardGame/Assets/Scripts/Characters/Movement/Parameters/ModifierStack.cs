using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    class ModifierStack<T> : ModifierStack where T : struct, IMovementStats<T>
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
    }

    class ModifierStack
    {
        public static ModifierStack<T> Create<T>() where T : struct, IMovementStats<T> => new();
    }
}
