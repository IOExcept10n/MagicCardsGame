using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.DialogSystem.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.ContextAccessors
{
    public class CardContextAccessor : DialogContextAccessor<CardDefinition, List<CardInstanceId>>
    {
        private const string Prefix = "Inventory.Card.";
        private const int PrefixLength = 15;

        public override string GetLabel(CardDefinition key) => $"{Prefix}{key.Id}";

        public static string GetCardId(string label) => label[PrefixLength..];

        public void SetById(IDialogContext dialogContext, string definitionId, List<CardInstanceId> cards) => dialogContext.SetValue(Prefix + definitionId, cards);

        public static IEnumerable<InventoryCard> GetCards(IDialogContext dialogContext)
            => dialogContext.Records
                .Where(x => x.Key.StartsWith(Prefix))
                .SelectMany(x => ((List<CardInstanceId>)x.Value).Select(y => new InventoryCard(GetCardId(x.Key), y)));
    }
}
