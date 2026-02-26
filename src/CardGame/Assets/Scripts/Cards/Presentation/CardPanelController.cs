using System.Collections.Specialized;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class CardPanelController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HandView handView;
        [SerializeField] private DeckView deckView;
        [SerializeField] private DiscardView discardView;
        [SerializeField] private TargetingController targetingController;
        [SerializeField] private CardInputController input;

        [Header("Systems")]
        public CardSystem CardSystem;
        public Character Character;

        public CardInputController Input => input;
        public TargetingController Targeting => targetingController;

        private Hand Hand => (Hand)CardSystem.Hand;
        private Deck Deck => (Deck)CardSystem.Deck;
        private DiscardPile Discard => (DiscardPile)CardSystem.DiscardPile;

        public DiscardView DiscardView => discardView;

        private CardHandNavigator navigator;
        private CardInstance selectedCard;

        private void Awake()
        {
            navigator = new CardHandNavigator(Hand, this, input);
        }

        private void OnEnable()
        {
            Hand.CollectionChanged += OnHandChanged;
            Deck.CollectionChanged += OnDeckChanged;
            Discard.CollectionChanged += OnDiscardChanged;
        }

        private void OnDisable()
        {
            Hand.CollectionChanged -= OnHandChanged;
            Deck.CollectionChanged -= OnDeckChanged;
            Discard.CollectionChanged -= OnDiscardChanged;
        }

        private void Update() => navigator?.Update();

        public void SelectCardByIndex(int index) => navigator.Select(index);

        private void OnHandChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            handView.Rebuild(Hand);
        }

        private void OnDeckChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            deckView.UpdateCount(Deck.Count);
        }

        private void OnDiscardChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            DiscardView.UpdateCount(Discard.Count);
        }

        public void SelectCard(CardInstance card, bool resetIndex = true)
        {
            if (card == null || card.IsBlocked)
                return;

            if (selectedCard == card)
                return;

            if (resetIndex) ClearSelection();

            selectedCard = card;
            if (resetIndex)
                navigator.UpdateSelectedIndex(Hand.IndexOf(card));
            handView.SetSelected(card);

            targetingController.StartTargeting(card, this);
        }

        public void ClearSelection()
        {
            selectedCard = null;
            targetingController.StopTargeting();
            navigator?.Reset();
        }

        public void PlaySelected(CardInputData data)
        {
            if (selectedCard == null)
                return;

            var card = selectedCard;
            ClearSelection();

            // Вызов логики системы карт
            CardSystem.TryPlay(card, data);
        }

        public void DiscardSelected()
        {
            if (selectedCard == null)
                return;

            var card = selectedCard;
            ClearSelection();

            Hand.Discard(card, Discard, Character);
        }
    }
}
