using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee.States
{
    public class BeeAttackState : ZonedState
    {
        private readonly SkillDefinition skill;

        public BeeAttackState(AIContext context) : base(context)
        {
            skill = Context.GetParameters<BeeAIParams>().AttackSkill;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<BeeIdleState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<BeeAIParams>();

            if (distance > param.AttackRadius)
                return SwitchState<BeeChaseState>();

            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<BeeAIParams>();

            if (distance <= param.AttackRadius)
            {
                return AIDecision.UseSkill(skill, new SkillContext
                {
                    Source = Context.Character,
                    Target = target.Transform.gameObject,
                    Direction = Context.DirectionTowardsTarget()
                });
            }

            return AIDecision.Move(Context.DirectionTowardsTarget());
        }
    }
}
