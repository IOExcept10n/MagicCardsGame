namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    interface IMovementModifier<T> where T : struct, IMovementStats
    {
        void Apply(ref T parameters);
    }

    interface IMovementModifier
    {
    }

    interface IMovementStats
    {
    }
}
