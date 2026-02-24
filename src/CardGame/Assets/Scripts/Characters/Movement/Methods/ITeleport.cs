using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods
{
    public interface ITeleport : IMovementMethod<Unit>
    {
        IMovementParameters<Unit> IMovementMethod<Unit>.Parameters => null;
        bool CanTeleport(Vector2 worldPosition);
        void Teleport(Vector2 worldPosition);
    }
}
