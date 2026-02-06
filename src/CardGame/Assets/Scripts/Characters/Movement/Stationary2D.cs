using MIDIFrogs.CardGame.Characters.Movement;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Assets.Scripts.Characters.Movement
{
    class Stationary2D : MovementComponent
    {
        public override bool IsMoving => false;

        public override int HorizontalDirection => 1;

        public override void Move(Vector2 direction)
        {
            // Do nothing!
        }
    }
}