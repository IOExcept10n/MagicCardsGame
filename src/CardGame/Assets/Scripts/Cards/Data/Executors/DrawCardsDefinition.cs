using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    /// <summary>
    /// Defines a type of the card execution that draws specific amount of cards from hand if possible.
    /// </summary>
    [CreateAssetMenu(menuName = "Cards/Executors/Draw Cards")]
    public class DrawCardsDefinition : CardExecutionDefinition
    {
        [SerializeField] private int amount;

        public override void Execute(CardExecutionContext ctx)
        {
            ctx.CardSystem.Draw(amount);
        }
    }
}
