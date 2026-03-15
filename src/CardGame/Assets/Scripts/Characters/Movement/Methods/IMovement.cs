using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities
{
    internal interface IMovement : IMovementCapability<MovementStats>
    {
        MovementParameters SpeedParameters { get; }
        IMovementParameters<MovementStats> IMovementCapability<MovementStats>.Parameters => SpeedParameters;
        void Move(Vector2 direction);
    }
}
