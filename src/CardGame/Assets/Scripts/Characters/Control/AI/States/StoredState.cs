using System;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    [Serializable]
    public abstract class StoredState : AIState
    {
        protected StoredState(AIContext context) : base(context) { }

        protected StateContainer States { get; private set; }

        private TickTimer delayedTransitionTimer;
        private Type delayedTargetState;
        private bool hasDelayedTransition;

        public virtual void Attach(StateContainer container) => States = container;

        public override void Enter()
        {
            base.Enter();

            delayedTransitionTimer = null;
            delayedTargetState = null;
            hasDelayedTransition = false;
        }

        protected virtual T SwitchState<T>() where T : StoredState =>
            States.OfType<T>().FirstOrDefault();

        protected virtual T SwitchStateIf<T>(bool condition) where T : StoredState =>
            condition ? SwitchState<T>() : null;

        protected void SetDelayedTransition<T>(float delay) where T : StoredState
        {
            delayedTargetState = typeof(T);
            delayedTransitionTimer = new TickTimer(delay, false);
            delayedTransitionTimer.OnElapsed += () => hasDelayedTransition = true;
        }

        public override AIState CheckTransitions(float deltaTime)
        {
            if (delayedTransitionTimer != null && !hasDelayedTransition)
                delayedTransitionTimer.Tick(deltaTime);

            if (hasDelayedTransition && delayedTargetState != null)
            {
                hasDelayedTransition = false;
                return States.FirstOrDefault(s => s.GetType() == delayedTargetState);
            }

            return base.CheckTransitions(deltaTime);
        }
    }
}
