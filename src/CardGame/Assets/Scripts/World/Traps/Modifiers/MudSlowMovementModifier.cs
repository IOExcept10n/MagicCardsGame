using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Traps.Modifiers
{
    public class MudSlowMovementModifier : IMovementModifier<MovementStats>
    {
        private readonly float maxSpeedMultiplier;
        private readonly float accelerationMultiplier;

        public MudSlowMovementModifier(float maxSpeedMultiplier, float accelerationMultiplier)
        {
            this.maxSpeedMultiplier = maxSpeedMultiplier;
            this.accelerationMultiplier = accelerationMultiplier;
        }

        public void Apply(ref MovementStats parameters)
        {
            parameters.maxSpeed *= maxSpeedMultiplier;
            parameters.acceleration *= accelerationMultiplier;
        }
    }
}
