namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public class CardLimit
    {
        public const int BaseHard = 10;
        public const int BaseSoft = 5;

        public int HardLimit => BaseHard;
        public int Modifier { get; set; }
        public int SoftLimit => BaseSoft + Modifier;

        public bool CanDraw(int currentHandSize) => currentHandSize <= SoftLimit;

        public bool ExceedsHardLimit(int currentHandSize) => currentHandSize > HardLimit;
    }
}
