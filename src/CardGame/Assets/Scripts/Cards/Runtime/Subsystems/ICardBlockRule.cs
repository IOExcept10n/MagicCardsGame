namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public interface ICardBlockRule
    {
        bool CanPlay(CardExecutionContext ctx);
    }
}