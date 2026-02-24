using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods
{
    public interface IJump : IMovementMethod<JumpStats>
    {
        JumpParameters JumpParameters { get; }
        IMovementParameters<JumpStats> IMovementMethod<JumpStats>.Parameters => JumpParameters;
        bool CanJump { get; }
        void RequestJump();
        void RestoreJump();
    }
}
