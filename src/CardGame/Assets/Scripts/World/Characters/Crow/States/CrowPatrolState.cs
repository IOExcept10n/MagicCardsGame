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
    internal class CrowPatrolState : PatrolState
    {
        public override void Enter()
        {
            base.Enter();
        }

        public CrowPatrolState(AIContext context) : base(context) { }
        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<CrowChaseState>();
            return base.CheckTransitions(deltaTime);
        }
    }
}