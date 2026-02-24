namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems
{
    public interface ICardCostModifier
    {
        int Modify(CardExecutionContext ctx, int currentCost);
    }
}