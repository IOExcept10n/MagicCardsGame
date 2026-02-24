using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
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
