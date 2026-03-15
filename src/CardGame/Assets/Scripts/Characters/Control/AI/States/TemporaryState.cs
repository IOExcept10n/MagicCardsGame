using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public abstract class TemporaryState<TNext> : StoredState where TNext : StoredState
    {
        private readonly TickTimer transitionTimer;
        private bool shouldTranslate;

        protected TemporaryState(AIContext context, float transitionTime) : base(context)
        {
            transitionTimer = new(transitionTime, false);
            transitionTimer.OnElapsed += () => shouldTranslate = true;
        }

        public override void Enter()
        {
            base.Enter();
            transitionTimer.Reset();
            shouldTranslate = false;
        }

        public override AIState CheckTransitions(float deltaTime) => SwitchStateIf<TNext>(shouldTranslate);

        public override AIDecision Decide(float deltaTime)
        {
            transitionTimer.Tick(deltaTime);
            return AIDecision.Idle;
        }
    }
}
