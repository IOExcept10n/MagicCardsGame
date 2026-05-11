using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck
{
    public class DeckGridController
    {
        private readonly ICardDefinitionProvider definitions;
        private readonly DeckController deck;
        private readonly SelectionController selection;

        private CardGridView view;

        public DeckGridController(
            ICardDefinitionProvider definitions,
            DeckController deck,
            SelectionController selection)
        {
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

        public void Refresh()
        {
            var data = deck.GetCards().Select(id => new CardItemVM
            {
                Id = id,
                Definition = definitions.Get(id),
                IsSelected = selection.IsSelected(id),
                IsInDeck = true
            });

            view.SetData(data);
        }
    }
}
