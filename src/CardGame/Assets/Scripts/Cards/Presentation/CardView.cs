using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class CardView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image icon;

        public CardInstance Card { get; private set; }
        public RectTransform Rect => (RectTransform)transform;

        private CardPanelController controller;

        public bool IsSelected { get; private set; }

        public void Bind(CardInstance card)
        {
            Card = card;
            Card.BlockStateChanged += OnBlockChanged;

            UpdateVisual();
        }

        public void Inject(CardPanelController ctrl)
        {
            controller = ctrl;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Card.IsBlocked)
                return;

            controller.SelectCard(Card);
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            UpdateVisual();
        }

        private void OnBlockChanged(CardInstance card)
        {
            UpdateVisual();

            if (card.IsBlocked && IsSelected)
                controller.ClearSelection();
        }

        private void UpdateVisual()
        {
            icon.sprite = Card.Definition.Icon;
            // тут обновление overlay, цвета, etc
        }
    }

}
