using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class ReturnState : StoredState
    {
        private const float stopDistance = 0.5f;

        public ReturnState(AIContext context) : base(context) { }

        public override AIDecision Decide(float deltaTime)
        {
            var distance = Context.DistanceToPatrolCenter();

            if (distance <= stopDistance)
                return AIDecision.Idle;

            return AIDecision.Move(Context.DirectionToPatrolCenter());
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.IsInPatrolZone() && Context.DistanceToPatrolCenter() < 1f)
                return SwitchState<PatrolState>();

            return null;
        }
    }
}
