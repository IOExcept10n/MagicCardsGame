using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    interface IMovementParameters<out T> where T : struct, IMovementStats<T>
    {
        T Stats { get; }
    }

    class ParametersBase : ScriptableObject
    {
    }
}
