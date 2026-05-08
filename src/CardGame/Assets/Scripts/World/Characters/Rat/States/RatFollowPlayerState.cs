using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    public class RatFollowPlayerState : ChaseState
    {
        public RatFollowPlayerState(AIContext context) : base(context)
        {
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            var baseTransition = base.CheckTransitions(deltaTime);
            if (baseTransition != null)
                return baseTransition;

            if (Context.Vision.PriorityTarget == null)
                return SwitchState<RatIdleState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<RatAIParams>();

            if (distance < param.FleeRadius)
                return SwitchState<RatFleeState>();

            if (distance < param.ShootRadius)
                return SwitchState<RatAttackState>();

            return null;
        }

        public override AIDecision Decide(float deltaTime)
        {
            var dir = Context.DirectionTowardsTarget();
            return AIDecision.Move(Vector2.right * dir.x);
        }
    }
}
