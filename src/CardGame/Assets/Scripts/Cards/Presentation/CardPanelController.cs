using System.Collections.Specialized;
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

        private CardInstance selectedCard;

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
            discardView.UpdateCount(Discard.Count);
        }

        public void SelectCard(CardInstance card)
        {
            if (card == null || card.IsBlocked)
                return;

            if (selectedCard == card)
                return;

            ClearSelection();

            selectedCard = card;
            handView.SetSelected(card);

            targetingController.StartTargeting(card, this);
        }

        public void ClearSelection()
        {
            if (selectedCard == null)
                return;

            targetingController.StopTargeting();
            handView.ClearSelection();
            selectedCard = null;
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
