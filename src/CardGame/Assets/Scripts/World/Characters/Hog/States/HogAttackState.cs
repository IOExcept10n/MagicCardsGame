using System;
using System.Collections.Generic;
using System.Text;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogAttackState : StoredState
    {
        private SkillDefinition goreSkill;
        private SkillDefinition chargeSkill;

        private float runTime;

        public HogAttackState(AIContext context) : base(context) { }

        public override void Enter()
        {
            runTime = 0;

            goreSkill ??= Context.Character.Skills.GetSkillById(
                Context.GetParameters<HogAIParams>().PrimaryAttackSkillId);

            chargeSkill ??= Context.Character.Skills.GetSkillById(
                Context.GetParameters<HogAIParams>().ChargeSkillId);
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<HogIdleState>();

            return null;
        }

        public override AIDecision Decide(float deltaTime)
        {
            runTime += deltaTime;

            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            Vector2 pos = Context.Character.Transform.position;
            Vector2 targetPos = target.Transform.position;

            Vector2 dir = (targetPos - pos).normalized;

            float distance = Vector2.Distance(pos, targetPos);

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

            if (runTime > Context.GetParameters<HogAIParams>().ChargeDecisionTime)
            {
                if (Context.Combat.Rng.Range(0f, 1f) < Context.GetParameters<HogAIParams>().ChargeChance)
                {
                    var ctx = new SkillContext
                    {
                        Source = Context.Character,
                        Target = target.Transform.gameObject
                    };

                    if (Context.Character.Skills.CanUseSkill(chargeSkill, ctx))
                        return AIDecision.UseSkill(chargeSkill, ctx);
                }
            }

            return AIDecision.Move(dir);
        }
    }
}
