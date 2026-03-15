namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public abstract class AIState
    {
        protected readonly AIContext Context;

        protected AIState(AIContext context)
        {
            Context = context;
        }

        public virtual void Enter() { }
        public virtual void Exit() { }
        public abstract AIDecision Decide(float deltaTime);
        public virtual AIState CheckTransitions(float deltaTime)
        {
            return null;
        }
    }
}
