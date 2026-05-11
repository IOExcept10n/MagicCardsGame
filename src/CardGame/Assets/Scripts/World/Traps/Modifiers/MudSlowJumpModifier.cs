using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Traps.Modifiers
{
    public class MudSlowJumpModifier : IMovementModifier<JumpStats>
    {
        private readonly float jumpHeightMultiplier;

        public MudSlowJumpModifier(float jumpHeightMultiplier)
        {
            this.jumpHeightMultiplier = jumpHeightMultiplier;
        }

        public void Apply(ref JumpStats parameters)
        {
            parameters.jumpHeight *= jumpHeightMultiplier;
        }
    }
}
