namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public readonly struct CardHistoryEntry
    {
        public readonly CardInstance Card;
        public readonly float Time;

        public CardHistoryEntry(CardInstance card, float time)
        {
            Card = card;
            Time = time;
        }
    }
}
