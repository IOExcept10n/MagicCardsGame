using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee.States
{
    public class BeeChaseState : ChaseState
    {
        public BeeChaseState(AIContext context) : base(context) { }

        public override AIState CheckTransitions(float deltaTime)
        {
            var baseTransition = base.CheckTransitions(deltaTime);
            if (baseTransition != null)
                return baseTransition;

            if (Context.Vision.PriorityTarget == null)
                return SwitchState<BeeIdleState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<BeeAIParams>();

            if (distance <= param.AttackRadius)
                return SwitchState<BeeAttackState>();

            return null;
        }

        public override AIDecision Decide(float deltaTime)
        {
            return AIDecision.Move(Context.DirectionTowardsTarget());
        }
    }
}
