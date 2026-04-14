using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public class InventoryComponent : CharacterComponent, IDeckBuilder
    {
        private IDefinitionDatabase<CardDefinition> cardDatabase;

        public IInventory Inventory { get; private set; }

        public IDeckValidator DeckValidator { get; private set; }

        public ICardDefinitionProvider CardDefinitionProvider { get; private set; }

        public IItemDefinitionProvider ItemDefinitionProvider { get; private set; }

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            cardDatabase = character.CharacterContext.GameDatabase.GetDatabase<CardDefinition>();
            DeckValidator = new DeckValidator(cardDatabase);
            Inventory = new Inventory();
            CardDefinitionProvider = new InventoryCardDefinitionProvider(Inventory.Cards, cardDatabase);
            ItemDefinitionProvider = new InventoryItemDefinitionProvider(character.CharacterContext.GameDatabase.GetDatabase<ItemDefinition>());
        }

        public bool TrySetDeck(IReadOnlyCollection<CardInstanceId> cards)
        {
            if (Inventory.TrySetDeck(cards, DeckValidator))
            {
                Character.Get<CardSystem>().InitializeDeck(cards.Select(x => cardDatabase.Get(Inventory.Cards[x].DefinitionId)));
                BroadcastEvent<DeckRebuiltEvent>(new(gameObject));
                return true;
            }
            return false;
        }

        public bool TrySetDeck(IReadOnlyCollection<CardInstanceId> cards)
        {
            if (Inventory.TrySetDeck(cards, DeckValidator))
            {
                BroadcastEvent<DeckRebuiltEvent>(new(gameObject));
                return true;
            }
            return false;
        }

        public void BindUI(IInventoryUIService service) => UIService = service;
    }
}
