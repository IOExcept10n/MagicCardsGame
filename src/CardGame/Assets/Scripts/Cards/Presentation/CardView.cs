using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class CardView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text costIndicator;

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
            // тут обновление overlay, цвета, etc
            icon.sprite = Card.Definition.Icon;
            background.color = Card.Definition.Type switch
            {
                Data.CardType.None => Color.white,
                Data.CardType.Attack => Color.lightPink,
                Data.CardType.Defense => Color.lightGreen,
                Data.CardType.Technique => Color.lightSkyBlue,
                Data.CardType.Special => Color.paleVioletRed,
                _ => Color.red,
            };
            // HACK: переделать сборку контекста, чтобы можно было получать текущий формируемый контекст для получения актуальной цены карты.
            costIndicator.text = controller.CardSystem.CostSystem.GetCost(controller.CardSystem.BuildContext(Card, default)).ToString();
        }
    }

}
