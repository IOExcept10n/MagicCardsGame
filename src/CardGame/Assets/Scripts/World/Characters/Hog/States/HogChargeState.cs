using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogChargeState : StoredState
    {
        private SkillDefinition chargeSkill;

        public HogChargeState(AIContext context) : base(context) { }

        public override void Enter()
        {
            chargeSkill ??= Context.GetParameters<HogAIParams>().ChargeSkill;

            SetDelayedTransition<HogIdleState>(Context.GetParameters<HogAIParams>().ChargeDuration);
        }

        public override AIDecision Decide(float deltaTime)
        {
            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            Vector2 dir = Context.DirectionTowardsTarget();

            var ctx = new SkillContext
            {
                Source = Context.Character,
                Direction = dir,
                Target = target.Transform.gameObject
            };

            if (Context.Character.Skills.CanUseSkill(chargeSkill, ctx))
                return AIDecision.UseSkill(chargeSkill, ctx);

            return AIDecision.Move(dir);
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<HogIdleState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
