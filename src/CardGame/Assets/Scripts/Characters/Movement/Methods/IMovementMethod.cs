using System;
using MIDIFrogs.CardGame.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Characters.Movement.Methods
{
    internal interface IMovementMethod<T> where T : struct, IMovementStats<T>
    {
        IMovementParameters<T> Parameters { get; }
    }

    [Serializable]
    public struct Unit : IMovementStats<Unit> { }
}