using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities
{
    public interface IDash : IMovementCapability<DashStats>
    {
        DashParameters DashParameters { get; }
        IMovementParameters<DashStats> IMovementCapability<DashStats>.Parameters => DashParameters;
        bool CanDash { get; }
        void Dash(Vector2 direction);
    }
}
