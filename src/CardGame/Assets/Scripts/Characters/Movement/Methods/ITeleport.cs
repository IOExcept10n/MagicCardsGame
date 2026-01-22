using MIDIFrogs.CardGame.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Movement.Methods
{
    interface ITeleport : IMovementMethod<Unit>
    {
        IMovementParameters<Unit> IMovementMethod<Unit>.Parameters => null;
        bool CanTeleport(Vector2 worldPosition);
        void Teleport(Vector2 worldPosition);
    }
}
