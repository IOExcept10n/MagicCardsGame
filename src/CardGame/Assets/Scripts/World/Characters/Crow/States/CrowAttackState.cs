using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow.States
{
    internal class CrowAttackState : ZonedState
    {
        private readonly SkillDefinition skill;
        public CrowAttackState(AIContext context) : base(context) 
        {
            skill = Context.GetParameters<CrowAIParams>().AttackSkill;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<CrowPatrolState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<CrowAIParams>();

            if (distance > param.AttackRadius)
                return SwitchState<CrowChaseState>();

            return base.CheckTransitions(deltaTime);
        }
        public override AIDecision Decide(float deltaTime)
        {
            var target = Context.Vision.PriorityTarget;
            if (target == null)
                return AIDecision.Idle;

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<CrowAIParams>();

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
