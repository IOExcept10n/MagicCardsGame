using System;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Handlers
{
    public static class InventorySaveHandler
    {
        public static InventoryData Capture(IInventory inventory)
        {
            return new InventoryData
            {
                cards = inventory.Cards.Cards
                    .Select(c =>
                        new CardModel
                        {
                            id = c.InstanceId.Value.ToString(),
                            definitionId = c.DefinitionId
                        })
                    .ToList(),
                deck = inventory.ActiveDeck
                    .Select(x => x.Value.ToString())
                    .ToList(),
                items = inventory.Items.Items
                    .Select(i =>
                        new ItemModel
                        {
                            count = i.Count,
                            definitionId = i.ItemId,
                        })
                    .ToList(),
            };
        }

        public static void Restore(InventoryComponent inventory, InventoryData data)
        {
            inventory.Inventory.Items.Reset(data.items.Select(i => new ItemInstance(i.definitionId, i.count)));
            inventory.Inventory.Cards.Reset(data.cards.Select(c => new InventoryCard(c.definitionId, new(Guid.Parse(c.id)))));
            inventory.TrySetDeck(data.deck.Select(x => new CardInstanceId(Guid.Parse(x))).ToList());
        }
    }
}
