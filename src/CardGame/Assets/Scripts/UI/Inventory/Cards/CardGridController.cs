using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards
{
    public class CardGridController
    {
        private readonly ICardInventory inventory;
        private readonly ICardDefinitionProvider definitions;
        private readonly DeckController deck;
        private readonly SelectionController selection;

        private CardGridView view;

        public CardGridController(
            ICardInventory inventory,
            ICardDefinitionProvider definitions,
            DeckController deck,
            SelectionController selection)
        {
            this.inventory = inventory;
            this.definitions = definitions;
            this.deck = deck;
            this.selection = selection;
        }

        public void Initialize(CardGridView view)
        {
            this.view = view;

            view.OnCardClicked += selection.Select;

            selection.OnCardSelected += _ => Refresh();
            deck.OnDeckChanged += Refresh;

            Refresh();
        }

        private void Refresh()
        {
            var data = inventory.Cards.Select(card =>
            {
                var def = definitions.Get(card.InstanceId);

                return new CardItemVM
                {
                    Id = card.InstanceId,
                    Definition = def,
                    IsSelected = selection.IsSelected(card.InstanceId),
                    IsInDeck = deck.Contains(card.InstanceId)
                };
            });

            view.SetData(data);
        }
    }
}
