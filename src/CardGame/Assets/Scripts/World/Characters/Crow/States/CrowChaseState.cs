using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow.States
{
    internal class CrowChaseState : ChaseState
    {
        private float diveDecisionTimer;

        public CrowChaseState(AIContext context) : base(context) {}

        public override void Enter()
        {
            base.Enter();
            diveDecisionTimer = 0f;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            var baseTransition = base.CheckTransitions(deltaTime);
            if (baseTransition != null)
                return baseTransition;

            if (Context.Vision.PriorityTarget == null)
                return SwitchState<CrowPatrolState>();

            var param = Context.GetParameters<CrowAIParams>();
            float distance = Context.DistanceToTarget();

            if (distance <= param.AttackRadius)
                return SwitchState<CrowAttackState>();

            if (param.DiveSkill != null && diveDecisionTimer >= param.DiveDecisionInterval)
            {
                diveDecisionTimer = 0f;
                if (Context.CharacterContext.Rng.Range(0f, 1f) < param.DiveChance)
                    return SwitchState<CrowChargeState>();
            }

            return null;
        }

        public override AIDecision Decide(float deltaTime)
        {
            diveDecisionTimer += deltaTime;
            return AIDecision.Move(Context.DirectionTowardsTarget());
        }
    }
}
