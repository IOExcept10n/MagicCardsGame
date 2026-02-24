using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods
{
    public interface IMovementMethod<T> where T : struct, IMovementStats
    {
        IMovementParameters<T> Parameters { get; }
    }

    [Serializable]
    public struct Unit : IMovementStats { }
}