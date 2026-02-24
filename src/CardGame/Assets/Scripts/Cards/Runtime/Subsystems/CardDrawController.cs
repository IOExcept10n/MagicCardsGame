using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class CardDrawController
    {
        private readonly TickTimer drawTimer = new(1.5f);
        private readonly CardSystem cards;

        public float Interval { get => drawTimer.Interval; set => drawTimer.Interval = value; }

        public CardDrawController(CardSystem cards)
        {
            this.cards = cards;
            drawTimer.OnElapsed += TryDrawOne;
        }

        public void Tick(float deltaTime) => drawTimer.Tick(deltaTime);

        private void TryDrawOne()
        {
            if (!cards.CanDraw())
                return;
            cards.Draw(1);
        }
    }
}