using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogChaseState : ChaseState
    {
        private float runTime;

        private SkillDefinition goreSkill;

        public HogChaseState(AIContext context) : base(context)
        {
            goreSkill ??= Context.GetParameters<HogAIParams>().PrimaryAttackSkill;
        }

        public override void Enter()
        {
            runTime = 0;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<HogIdleState>();

            if (runTime >= Context.GetParameters<HogAIParams>().ChargeDecisionTime)
                return SwitchState<HogChargeState>();

            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            runTime += deltaTime;

            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            Vector2 pos = Context.Character.Transform.position;
            Vector2 targetPos = target.Transform.position;

            float distance = Vector2.Distance(pos, targetPos);
            Vector2 dir = (targetPos - pos).normalized;

            if (distance <= Context.GetParameters<HogAIParams>().AttackDistance)
            {
                var ctx = new SkillContext
                {
                    Source = Context.Character,
                    Target = target.Transform.gameObject
                };

                if (Context.Character.Skills.CanUseSkill(goreSkill, ctx))
                    return AIDecision.UseSkill(goreSkill, ctx);
            }

            return AIDecision.Move(dir);
        }
    }
}
