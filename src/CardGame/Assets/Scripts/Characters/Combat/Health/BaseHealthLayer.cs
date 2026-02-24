using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    internal class BaseHealthLayer : IHealthLayer
    {
        public float Current { get; private set; }
        public float Max { get; private set; }

        public int Priority => 0;

        public BaseHealthLayer(float max)
        {
            Max = max;
            Current = max;
        }

        public float AbsorbDamage(float amount, DamageContext ctx)
        {
            float absorbed = Mathf.Min(Current, amount);
            Current -= absorbed;
            return amount - absorbed;
        }

        public float Heal(float amount)
        {
            float healed = Mathf.Min(Max - Current, amount);
            Current += healed;
            return amount - healed;
        }

        public void ModifyMax(float delta)
        {
            Max += delta;
            Current += delta; // опционально
        }
    }
}