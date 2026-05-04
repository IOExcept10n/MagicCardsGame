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
            base.CheckTransitions(deltaTime);
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<RatIdleState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<RatAIParams>();
            if (distance < param.FleeRadius)
                return SwitchState<RatFleeState>();
            return SwitchStateIf<RatAttackState>(distance < param.ShootRadius);
        }

        public override AIDecision Decide(float deltaTime)
        {
            base.Decide(deltaTime);
            return AIDecision.Move(Vector2.right * Context.DirectionTowardsTarget().x);
        }
    }
}
