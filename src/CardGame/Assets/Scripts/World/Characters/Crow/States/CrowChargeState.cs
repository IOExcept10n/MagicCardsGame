using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow.States
{
    class CrowChargeState : StoredState
    {
        public CrowChargeState(AIContext context) : base(context) {}

        public override AIState CheckTransitions(float deltaTime)
        {
            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            throw new NotImplementedException();
        }
    }
}
