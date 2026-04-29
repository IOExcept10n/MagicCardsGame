using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    public class RatFleeState : StoredState
    {
        public RatFleeState(AIContext context) : base(context)
        {
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<RatIdleState>();

            if (Context.DistanceToTarget() > Context.GetParameters<RatAIParams>().FleeRadius)
                return SwitchState<RatIdleState>();
            return null;
        }

        public override AIDecision Decide(float deltaTime)
        {
            var target = Context.Vision.PriorityTarget;
            var direction = Context.Character.transform.position - target.Transform.position;
            direction = direction.normalized;
            return AIDecision.Move(Vector2.right * direction.x);
        }
    }
}
