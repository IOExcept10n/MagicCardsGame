using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public abstract class TargetingMode
    {
        protected CardInstance card;
        protected CardPanelController panel;

        public void Initialize(CardInstance card, CardPanelController panel)
        {
            this.card = card;
            this.panel = panel;
        }

        public abstract void Enter();

        public abstract void Update();

        public abstract void Exit();
    }
}
