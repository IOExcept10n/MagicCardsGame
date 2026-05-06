using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Rat.States
{
    public class RatAttackState : ZonedState
    {
        private readonly SkillDefinition skill;

        public RatAttackState(AIContext context) : base(context)
        {
            skill = Context.GetParameters<RatAIParams>().AttackSkill;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget == null)
                return SwitchState<RatIdleState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<RatAIParams>();

            if (distance < param.FleeRadius)
                return SwitchState<RatFleeState>();

            if (distance > param.ShootRadius)
                return SwitchState<RatFollowPlayerState>();

            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            return AIDecision.UseSkill(skill, new()
            {
                Direction = Context.DirectionTowardsTarget(),
                Source = Context.Character,
            });
        }
    }
}
