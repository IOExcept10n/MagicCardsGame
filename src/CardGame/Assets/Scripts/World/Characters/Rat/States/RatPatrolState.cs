using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    internal class RatPatrolState : PatrolState
    {
        bool pointReached = false;

        public RatPatrolState(AIContext context)
            : base(context)
        {
        }

        public override void Enter()
        {
            base.Enter();
            pointReached = false;
            SetDelayedTransition<IdleState>(Context.GetParameters<RatAIParams>().PatrolTime);
        }

        protected override void PickNewPoint()
        {
            base.PickNewPoint();
            targetPoint.y = Context.Character.Transform.position.y;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (pointReached)
                return SwitchState<RatIdleState>();
            if (Context.DistanceToTarget() < Context.GetParameters<RatAIParams>().FleeRadius)
                return SwitchState<RatFleeState>();
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<RatFollowPlayerState>();
            return base.CheckTransitions(deltaTime);
        }

        protected override void OnPointReached()
        {
            pointReached = true;
        }

        public override AIDecision Decide(float deltaTime)
        {
            base.Decide(deltaTime);

            if (!Context.IsInPatrolZone())
                return AIDecision.Move(Context.DirectionToPatrolCenter());

            return AIDecision.Move(0.5f * (targetPoint.x - Context.Character.Transform.position.x) * Vector2.right);
        }
    }
}
