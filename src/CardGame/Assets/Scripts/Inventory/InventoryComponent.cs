using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public class InventoryComponent : CharacterComponent
    {
        private IDefinitionDatabase<CardDefinition> cardDatabase;

        public IInventory Inventory { get; private set; }

        public IDeckValidator DeckValidator { get; private set; }

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            cardDatabase = character.CharacterContext.GameDatabase.GetDatabase<CardDefinition>();
            DeckValidator = new DeckValidator(cardDatabase);
            Inventory = new Inventory();
        }
    }
}
