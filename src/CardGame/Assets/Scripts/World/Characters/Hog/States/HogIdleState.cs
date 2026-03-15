using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogIdleState : TemporaryState<HogPatrolState>
    {
        public HogIdleState(AIContext context)
            : base(context, context.GetParameters<HogAIParams>().IdleDuration)
        {
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<HogAttackState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
