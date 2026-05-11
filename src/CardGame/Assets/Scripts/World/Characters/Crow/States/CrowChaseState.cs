using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee;
using MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow.States
{
    internal class CrowChaseState : ChaseState
    { 
        //тут вызываем рывок
        public CrowChaseState(AIContext context) : base(context) {}

        public override AIState CheckTransitions(float deltaTime)
        {
            var baseTransition = base.CheckTransitions(deltaTime);
            if (baseTransition != null)
                return baseTransition;

            if (Context.Vision.PriorityTarget == null)
                return SwitchState<CrowPatrolState>();

            float distance = Context.DistanceToTarget();
            var param = Context.GetParameters<CrowAIParams>();

            if (distance <= param.AttackRadius)
                return SwitchState<CrowAttackState>();

            return null;
        }

        public override AIDecision Decide(float deltaTime)
        {
            return AIDecision.Move(Context.DirectionTowardsTarget());
        }
    }
}
