using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog.States
{
    public class HogPatrolState : TemporaryState<HogIdleState>
    {
        private Vector2 direction;

        public HogPatrolState(AIContext context)
            : base(context, context.GetParameters<HogAIParams>().PatrolDuration)
        {
        }

        public override void Enter()
        {
            base.Enter();

            var rng = Context.CharacterContext.Rng;

            direction = new Vector2(
                rng.Range(-5f, 5f),
                rng.Range(-5f, 5f)
            );

            if (direction.sqrMagnitude > 1)
                direction.Normalize();
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<HogAttackState>();

            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            base.Decide(deltaTime);
            return AIDecision.Move(direction);
        }
    }
}
