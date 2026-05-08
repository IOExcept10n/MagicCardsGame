using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class PatrolState : ZonedState
    {
        protected Vector2 targetPoint;

        public PatrolState(AIContext context) : base(context)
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
            {
                OnPointReached();
            }

            return AIDecision.Move((targetPoint - (Vector2)Context.Character.Transform.position).normalized);
        }

        protected virtual void OnPointReached() => PickNewPoint();

        protected virtual void PickNewPoint()
        {
            var bounds = Context.Zones.PatrolZone;
            var size = bounds.GetSize();

            targetPoint = bounds.GetCenter() +
                new Vector2(
                Random.Range(-size.x, size.x),
                Random.Range(-size.y, size.y)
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
