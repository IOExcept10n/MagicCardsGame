using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public abstract class ZonedState : StoredState
    {
        protected ZonedState(AIContext context) : base(context) { }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (!Context.IsInChaseZone())
                return SwitchState<ReturnState>();

            return base.CheckTransitions(deltaTime);
        }
    }
}
