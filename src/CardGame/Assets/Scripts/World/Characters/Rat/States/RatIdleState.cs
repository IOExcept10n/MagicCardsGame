using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    internal class RatIdleState : TemporaryState<RatPatrolState>
    {
        public RatIdleState(AIContext context)
            : base(context, context.GetParameters<RatAIParams>().IdleTime)
        {
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.DistanceToTarget() < Context.GetParameters<RatAIParams>().FleeRadius)
                return SwitchState<RatFleeState>();
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<RatFollowPlayerState>();
            return base.CheckTransitions(deltaTime);
        }
    }
}
