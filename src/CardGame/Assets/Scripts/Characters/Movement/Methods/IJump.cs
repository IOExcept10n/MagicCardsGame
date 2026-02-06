using MIDIFrogs.CardGame.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Characters.Movement.Methods
{
    interface IJump : IMovementMethod<JumpStats>
    {
        JumpParameters JumpParameters { get; }
        IMovementParameters<JumpStats> IMovementMethod<JumpStats>.Parameters => JumpParameters;
        bool CanJump { get; }
        void RequestJump();
        void RestoreJump();
    }
}
