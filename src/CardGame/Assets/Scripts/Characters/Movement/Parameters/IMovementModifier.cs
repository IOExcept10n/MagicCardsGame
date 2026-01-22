namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    interface IMovementModifier<T> where T : struct, IMovementStats<T>
    {
        void Apply(ref T parameters);
    }

    interface IMovementModifier
    {
    }

    interface IMovementStats<TSelf> where TSelf : struct, IMovementStats<TSelf>
    {
    }
}
