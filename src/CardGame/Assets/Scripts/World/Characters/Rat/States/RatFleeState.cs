using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    public class RatFleeState : ZonedState
    {
        public RatFleeState(AIContext context) : base(context)
        {
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<RatIdleState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<RatAIParams>();

            if (distance > param.FleeRadius)
                return SwitchState<RatFollowPlayerState>();

            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            Vector2 dir = (Context.Character.transform.position - target.Transform.position).normalized;

            return AIDecision.Move(0.7f * dir.x * Vector2.right);
        }
    }
}
