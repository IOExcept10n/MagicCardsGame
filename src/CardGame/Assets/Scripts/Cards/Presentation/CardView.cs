using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    [RequireComponent(typeof(CanvasGroup))]
    public class CardView : 
        MonoBehaviour,
        IPointerClickHandler,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text costIndicator;

        private CanvasGroup canvasGroup;
        private Vector2 originalPos;
        private bool dragTriggeredTargeting;

        public CardInstance Card { get; private set; }
        public RectTransform Rect => (RectTransform)transform;

        private CardPanelController controller;

        public bool IsSelected { get; private set; }

        private void Awake()
        {
            canvasGroup = gameObject.GetComponent<CanvasGroup>();
        }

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

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (Card.IsBlocked)
                return;

            originalPos = Rect.anchoredPosition;
            dragTriggeredTargeting = false;

            canvasGroup.blocksRaycasts = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            Rect.anchoredPosition += eventData.delta / Rect.localScale;

            if (!dragTriggeredTargeting && IsAboveHand())
            {
                dragTriggeredTargeting = true;

                canvasGroup.alpha = 0.5f;

                controller.SelectCard(Card);
                controller.Targeting.StartTargeting(Card, controller, true);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            canvasGroup.blocksRaycasts = true;

            if (!dragTriggeredTargeting)
            {
                controller.SelectCard(Card);
                Rect.anchoredPosition = originalPos;
                return;
            }

            if (IsOverDiscard())
            {
                controller.DiscardSelected();
                return;
            }

            if (IsAboveHand())
            {
                controller.Targeting.ReleaseCast();
            }
            else
            {
                controller.ClearSelection();
            }

            Rect.anchoredPosition = originalPos;
            canvasGroup.alpha = 1f;
        }


        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            UpdateVisual();
        }

        private bool IsAboveHand()
        {
            return Rect.anchoredPosition.y > ((RectTransform)controller.transform).rect.yMax;
        }

        private bool IsOverDiscard()
        {
            if (controller.Input.IsGamepadAim) return false;
            
            return RectTransformUtility.RectangleContainsScreenPoint(
                controller.DiscardView.DropZone,
                controller.Input.Aim);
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
