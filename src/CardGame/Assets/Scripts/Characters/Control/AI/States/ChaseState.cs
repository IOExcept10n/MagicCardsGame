namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class ChaseState : ZonedState
    {
        public ChaseState(AIContext context) : base(context) { }

        public override AIDecision Decide(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return AIDecision.Idle;

            if (!Context.IsInChaseZone())
                return AIDecision.Move(Context.DirectionToPatrolCenter());

            return AIDecision.Move(Context.DirectionTowardsTarget());
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<ReturnState>();

            if (!Context.IsInChaseZone())
                return SwitchState<ReturnState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
