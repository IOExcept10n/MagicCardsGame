using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities
{
    public interface ITeleport : IMovementCapability<Unit>
    {
        IMovementParameters<Unit> IMovementCapability<Unit>.Parameters => null;
        bool CanTeleport(Vector2 worldPosition);
        void Teleport(Vector2 worldPosition);
    }
}
