using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods
{
    internal interface IMovement : IMovementMethod<MovementStats>
    {
        MovementParameters SpeedParameters { get; }
        IMovementParameters<MovementStats> IMovementMethod<MovementStats>.Parameters => SpeedParameters;
        void Move(Vector2 direction);
    }
}
