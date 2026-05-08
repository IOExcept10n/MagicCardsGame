using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogPatrolState : PatrolState
    {
        public HogPatrolState(AIContext context) : base(context) { }

        public override void Enter()
        {
            base.Enter();
            SetDelayedTransition<HogIdleState>(Context.GetParameters<HogAIParams>().PatrolDuration);
        }

        protected override void PickNewPoint()
        {
            targetPoint = new UnityEngine.Vector2(Context.Character.transform.position.x + Context.CharacterContext.Rng.Range(-10, 10), Context.Character.transform.position.y);
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<HogChaseState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
