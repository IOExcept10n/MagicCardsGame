using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview
{
    public class CardPreviewController
    {
        private readonly ICardDefinitionProvider definitions;
        private readonly DeckController deck;

        private CardInstanceId current;
        private CardPreviewView view;

        public CardPreviewController(
            ICardDefinitionProvider definitions,
            DeckController deck)
        {
            this.definitions = definitions;
            this.deck = deck;
        }

        public void Initialize(
            SelectionController selection,
            CardPreviewView view)
        {
            this.view = view;

            selection.OnCardSelected += OnCardSelected;
            view.OnToggleClicked += OnToggleClicked;
            deck.OnDeckChanged += Update;
        }

        private void OnCardSelected(CardInstanceId id)
        {
            if (id == default)
            {
                view.Clear();
                return;
            }

            current = id;

            var def = definitions.Get(id);
            view.Render(def);

            Update();
        }

        private void OnToggleClicked()
        {
            deck.Toggle(current);
            Update();
        }

        private void Update()
        {
            bool inDeck = deck.Contains(current);
            view.SetToggleState(inDeck);
        }
    }
}
