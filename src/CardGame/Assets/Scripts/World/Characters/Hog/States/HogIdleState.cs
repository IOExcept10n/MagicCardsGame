using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogIdleState : IdleState
    {
        public HogIdleState(AIContext context) : base(context) { }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<HogChaseState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
