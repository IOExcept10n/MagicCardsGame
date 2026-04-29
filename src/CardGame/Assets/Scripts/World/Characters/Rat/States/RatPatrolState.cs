using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    internal class RatPatrolState : TemporaryState<RatIdleState>
    {
        private float direction;

        public RatPatrolState(AIContext context)
            : base(context, context.GetParameters<RatAIParams>().PatrolTime)
        {
        }

        public override void Enter()
        {
            base.Enter();
            direction = Context.CharacterContext.Rng.Range(-1, 1);
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.DistanceToTarget() < Context.GetParameters<RatAIParams>().FleeRadius)
                return SwitchState<RatFleeState>();
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<RatFollowPlayerState>();
            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            base.Decide(deltaTime);
            return AIDecision.Move(Vector2.right * direction);
        }
    }
}