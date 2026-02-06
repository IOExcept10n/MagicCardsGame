namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    interface IMovementModifierResolver
    {
        bool SupportsModifiers<T>() where T : struct, IMovementStats;

        ModifierStack<T> GetModifierStack<T>() where T : struct, IMovementStats;
    }
}