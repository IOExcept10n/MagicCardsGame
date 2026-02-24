using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    interface IHealthLayer
    {
        float Current { get; }
        float Max { get; }
        int Priority { get; }

        float AbsorbDamage(float amount, DamageContext ctx);
        float Heal(float amount);
    }
}
