using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards
{
    public class CardInventory : ICardInventory
    {
        private readonly Dictionary<CardInstanceId, InventoryCard> cardsIndex = new();

        public InventoryCard this[CardInstanceId instanceId] => cardsIndex[instanceId];

        public IReadOnlyCollection<InventoryCard> Cards => cardsIndex.Values;

        public InventoryCard Add(CardDefinition definition)
        {
            var card = new InventoryCard(definition.Id);
            cardsIndex[card.InstanceId] = card;
            return card;
        }

        public bool Contains(CardDefinition definition)
            => cardsIndex.Values.Any(x => x.DefinitionId == definition.Id);

        public int Count(CardDefinition definition)
            => cardsIndex.Values.Count(x => x.DefinitionId == definition.Id);

        public bool Remove(CardInstanceId instanceId) => cardsIndex.Remove(instanceId);

        public void Clear() => cardsIndex.Clear();

        public void Reset(IEnumerable<InventoryCard> cards)
        {
            cardsIndex.Clear();
            foreach (var card in cards)
            {
                cardsIndex[card.InstanceId] = card;
            }
        }
    }
}
