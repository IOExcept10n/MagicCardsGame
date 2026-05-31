using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public abstract class TargetingMode
    {
        protected CardInstance card;
        protected CardPanelController panel;
        protected bool castOnRelease;

        public void Initialize(CardInstance card, CardPanelController panel, bool castOnRelease = false)
        {
            this.card = card;
            this.panel = panel;
            this.castOnRelease = castOnRelease;
        }

        public abstract void Enter();

        public abstract void Update();

        public abstract void Exit();

        public abstract void TryReleaseCast();

        public bool CanProcessTargeting() => panel.IsTargetingAllowed();
    }
}
