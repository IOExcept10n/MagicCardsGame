using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class PatrolState : ZonedState
    {
        private Vector2 targetPoint;

        public PatrolState(AIContext context, float patrolTime = float.PositiveInfinity) : base(context)
        {
        }

        public override void Enter()
        {
            base.Enter();
            PickNewPoint();
        }

        public override AIDecision Decide(float deltaTime)
        {
            if (!Context.IsInPatrolZone())
                return AIDecision.Move(Context.DirectionToPatrolCenter());

            if (Vector2.Distance(Context.Character.Transform.position, targetPoint) < 0.5f)
                PickNewPoint();

            return AIDecision.Move((targetPoint - (Vector2)Context.Character.Transform.position).normalized);
        }

        private void PickNewPoint()
        {
            var bounds = Context.Zones.PatrolZone.bounds;

            targetPoint = new Vector2(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y)
            );
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<ChaseState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
