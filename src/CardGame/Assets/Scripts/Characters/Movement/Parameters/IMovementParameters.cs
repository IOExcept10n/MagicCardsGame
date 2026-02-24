using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    public interface IMovementParameters<out T> where T : struct, IMovementStats
    {
        T Stats { get; }
    }

    public class ParametersBase : ScriptableObject
    {
    }
}
