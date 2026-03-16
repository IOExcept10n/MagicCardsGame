using System.Collections.Specialized;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Manages the card panel UI, including hand, deck, discard views and user interactions.
    /// </summary>
    public class CardPanelController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HandView handView;
        [SerializeField] private DeckView deckView;
        [SerializeField] private DiscardView discardView;
        [SerializeField] private TargetingController targetingController;
        [SerializeField] private CardInputController input;

        [Header("Systems")]
        /// <summary>
        /// Runtime card system managing deck, hand, discard, and card resolution.
        /// </summary>
        public CardSystem CardSystem;

        /// <summary>
        /// Character owning the cards.
        /// </summary>
        public Character Character;

        /// <summary>
        /// Input controller for card navigation and actions.
        /// </summary>
        public CardInputController Input => input;

        /// <summary>
        /// Targeting controller used to visualize and execute card targeting.
        /// </summary>
        public TargetingController Targeting => targetingController;

        private Hand Hand => (Hand)CardSystem.Hand;
        private Deck Deck => (Deck)CardSystem.Deck;
        private DiscardPile Discard => (DiscardPile)CardSystem.DiscardPile;

        /// <summary>
        /// Reference to the discard view component.
        /// </summary>
        public DiscardView DiscardView => discardView;

        private CardHandNavigator navigator;
        private CardInstance selectedCard;

        private void OnEnable()
        {
            SubscribeToEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }

        private void Start()
        {
            InitializeCardPanel();
        }

        public void Initialize(CardSystem cardSystem, Character character)
        {
            CardSystem = cardSystem;
            Character = character;
            navigator = new(Hand, this, input);

            SubscribeToEvents();
            InitializeCardPanel();
        }

        private void SubscribeToEvents()
        {
            if (CardSystem == null) return;

            Hand.CollectionChanged += OnHandChanged;
            Deck.CollectionChanged += OnDeckChanged;
            Discard.CollectionChanged += OnDiscardChanged;
        }

        private void UnsubscribeFromEvents()
        {
            if (CardSystem == null) return;

            Hand.CollectionChanged -= OnHandChanged;
            Deck.CollectionChanged -= OnDeckChanged;
            Discard.CollectionChanged -= OnDiscardChanged;
        }

        private void InitializeCardPanel()
        {
            if (CardSystem == null) return;

            handView.Rebuild(Hand);
            deckView.UpdateCount(Deck.Count);
            DiscardView.UpdateCount(Discard.Count);
        }

        private void Update() => navigator?.Update();

        /// <summary>
        /// Selects a card by its index in hand.
        /// </summary>
        /// <param name="index">Index of the card to select.</param>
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

        /// <summary>
        /// Selects the specified card and optionally updates the navigator index.
        /// </summary>
        /// <param name="card">Card instance to select.</param>
        /// <param name="resetIndex">Whether to reset the navigator index.</param>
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

        /// <summary>
        /// Clears the currently selected card and stops targeting.
        /// </summary>
        public void ClearSelection()
        {
            selectedCard = null;
            targetingController.StopTargeting();
            navigator?.Reset();
        }

        /// <summary>
        /// Plays the currently selected card using the provided input data.
        /// </summary>
        /// <param name="data">Input data specifying target and destination.</param>
        public void PlaySelected(CardInputData data)
        {
            if (selectedCard == null)
                return;

            var card = selectedCard;
            ClearSelection();

            CardSystem.TryPlay(card, data);
        }

        /// <summary>
        /// Discards the currently selected card.
        /// </summary>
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
