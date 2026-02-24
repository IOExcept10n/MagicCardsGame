using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods
{
    public interface IDash : IMovementMethod<DashStats>
    {
        DashParameters DashParameters { get; }
        IMovementParameters<DashStats> IMovementMethod<DashStats>.Parameters => DashParameters;
        bool CanDash { get; }
        void Dash(Vector2 direction);
    }
}
