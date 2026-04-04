namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage
{
    public interface IDamageModifier : IModifier
    {
        void Modify(ref DamageContext context);
    }
}
