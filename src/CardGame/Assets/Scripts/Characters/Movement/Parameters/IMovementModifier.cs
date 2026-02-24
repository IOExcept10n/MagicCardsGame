namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    public interface IMovementModifier<T> where T : struct, IMovementStats
    {
        void Apply(ref T parameters);
    }

    public interface IMovementModifier
    {
    }

    public interface IMovementStats
    {
    }
}
