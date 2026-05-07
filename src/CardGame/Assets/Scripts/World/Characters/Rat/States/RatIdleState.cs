using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    internal class RatIdleState : IdleState
    {
        public RatIdleState(AIContext context) : base(context)
        {
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return base.CheckTransitions(deltaTime);

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<RatAIParams>();

            if (distance < param.FleeRadius)
                return SwitchState<RatFleeState>();

            return SwitchState<RatFollowPlayerState>();
        }
    }
}
