using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class ManaSystem
    {
        public int Current { get; private set; }
        public int Max { get; private set; }

        public void Initialize(int max)
        {
            Max = max;
            Current = max;
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0)
                return true;

            if (Current < amount)
                return false;

            Current -= amount;
            return true;
        }

        public void Restore(int amount)
        {
            Current = Math.Min(Current + amount, Max);
        }

        public void AddMax(int amount)
        {
            Max += amount;
            Current = Math.Min(Current, Max);
        }

        public void Set(int value)
        {
            Current = Math.Clamp(value, 0, Max);
        }
    }

}
