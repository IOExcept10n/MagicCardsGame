using MIDIFrogs.CardGame.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Movement.Methods
{
    interface IDash : IMovementMethod<DashStats>
    {
        DashParameters DashParameters { get; }
        IMovementParameters<DashStats> IMovementMethod<DashStats>.Parameters => DashParameters;
        bool CanDash { get; }
        void Dash(Vector2 direction);
    }
}
