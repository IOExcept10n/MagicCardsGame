using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    /// <summary>
    /// Controls automatic periodic card drawing.
    /// </summary>
    public class CardDrawController
    {
        private readonly TickTimer drawTimer = new(1.5f);
        private readonly CardSystem cards;

        /// <summary>
        /// Interval in seconds between automatic draw attempts.
        /// </summary>
        public float Interval
        {
            get => drawTimer.Interval;
            set => drawTimer.Interval = value;
        }

        /// <summary>
        /// Initializes the draw controller.
        /// <br/>
        /// Subscribes to timer elapsed event.
        /// </summary>
        /// <param name="cards">Owning card system.</param>
        public CardDrawController(CardSystem cards)
        {
            this.cards = cards;
            drawTimer.OnElapsed += OnTimerElapsed;
        }

        /// <summary>
        /// Advances internal timer.
        /// </summary>
        /// <param name="deltaTime">Elapsed time in seconds.</param>
        /// <remarks>
        /// Should be called once per frame from the owning system.
        /// </remarks>
        public void Tick(float deltaTime) => drawTimer.Tick(deltaTime);

        private void OnTimerElapsed() => cards.TryDrawOne();
    }
}