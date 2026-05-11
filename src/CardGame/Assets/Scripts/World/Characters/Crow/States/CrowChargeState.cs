using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow.States
{
    internal class CrowChargeState : StoredState
    {
        private readonly SkillDefinition diveSkill;
        private float elapsed;
        private bool hasFired;

        public CrowChargeState(AIContext context) : base(context)
        {
            diveSkill = Context.GetParameters<CrowAIParams>().DiveSkill;
        }

        public override void Enter()
        {
            base.Enter();

            elapsed = 0f;
            hasFired = false;

            var param = Context.GetParameters<CrowAIParams>();
            SetDelayedTransition<CrowChaseState>(param.DiveChargeDuration + param.DiveDuration);
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<CrowPatrolState>();

            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            elapsed += deltaTime;

            var param = Context.GetParameters<CrowAIParams>();

            if (elapsed < param.DiveChargeDuration)
                return AIDecision.Idle;

            if (!hasFired && diveSkill != null)
            {
                hasFired = true;

                var skillCtx = new SkillContext
                {
                    Source = Context.Character,
                    Direction = Context.DirectionTowardsTarget(),
                    Target = target.Transform.gameObject
                };

                if (Context.Character.Skills.CanUseSkill(diveSkill, skillCtx))
                    return AIDecision.UseSkill(diveSkill, skillCtx);
            }

            return AIDecision.Idle;
        }
    }
}
