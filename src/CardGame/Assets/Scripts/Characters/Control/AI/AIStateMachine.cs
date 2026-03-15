using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public class AIStateMachine
    {
        private AIState current;

        public void SetState(AIState state)
        {
            if (current != null) current.Exit();
            current = state;
            current.Enter();
        }

        public AIDecision Decide(float deltaTime)
        {
            var transition = current.CheckTransitions(deltaTime);
            if (transition != null) SetState(transition);
            return current.Decide(deltaTime);
        }
    }
}
