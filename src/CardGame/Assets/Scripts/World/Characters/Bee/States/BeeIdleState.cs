using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee.States
{
    public class BeeIdleState : IdleState
    {
        public BeeIdleState(AIContext context) : base(context) { }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
            {
                var param = Context.GetParameters<BeeAIParams>();

                if (Context.DistanceToTarget() <= param.AttackRadius)
                    return SwitchState<BeeAttackState>();

                return SwitchState<BeeChaseState>();
            }

            return base.CheckTransitions(deltaTime);
        }
    }
}
