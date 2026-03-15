using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities
{
    public interface IJump : IMovementCapability<JumpStats>
    {
        JumpParameters JumpParameters { get; }
        IMovementParameters<JumpStats> IMovementCapability<JumpStats>.Parameters => JumpParameters;
        bool CanJump { get; }
        void RequestJump();
        void RestoreJump();
    }
}
