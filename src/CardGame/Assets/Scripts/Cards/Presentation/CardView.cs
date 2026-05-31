using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Handles the visual representation and user interaction of a single card.
    /// </summary>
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

        private RectTransform canvasRect;
        private CanvasGroup canvasGroup;
        private Vector2 originalPos;
        private Vector3 originalScale;
        private bool dragTriggeredTargeting;

        /// <summary>
        /// Card instance bound to this view.
        /// </summary>
        public CardInstance Card { get; private set; }

        /// <summary>
        /// RectTransform of this card view.
        /// </summary>
        public RectTransform Rect => (RectTransform)transform;

        private CardPanelController controller;

        /// <summary>
        /// True if the card is currently selected.
        /// </summary>
        public bool IsSelected { get; private set; }

        private void Awake()
        {
            canvasGroup = gameObject.GetComponent<CanvasGroup>();
        }

        /// <summary>
        /// Binds a card instance to this view and updates visuals.
        /// </summary>
        /// <param name="card">Card instance to bind.</param>
        public void Bind(CardInstance card)
        {
            Card = card;
            Card.BlockStateChanged += OnBlockChanged;

            UpdateVisual();
        }

        /// <summary>
        /// Injects the panel controller that manages card interactions.
        /// </summary>
        /// <param name="ctrl">Controller instance.</param>
        public void Inject(CardPanelController ctrl)
        {
            controller = ctrl;
            canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
        }

        /// <summary>
        /// Handles pointer click events.
        /// <br/>
        /// Selects the card unless it is blocked.
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (Card.IsBlocked)
                return;

            controller.SelectCard(Card);
        }

        /// <summary>
        /// Begins drag operation.
        /// <br/>
        /// Stores original position and disables raycasts for smooth dragging.
        /// </summary>
        public void OnBeginDrag(PointerEventData eventData)
        {
            originalPos = Rect.anchoredPosition;
            dragTriggeredTargeting = false;

            canvasGroup.blocksRaycasts = false;

            originalScale = Rect.localScale;
            Rect.localScale = originalScale * 0.7f;
        }

        /// <summary>
        /// Updates card position during drag and starts targeting if dragged above hand.
        /// </summary>
        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint);

            Rect.anchoredPosition = localPoint;

            if (!dragTriggeredTargeting && IsAboveHand())
            {
                dragTriggeredTargeting = true;

                canvasGroup.alpha = 0.5f;

                controller.SelectCard(Card);
                controller.Targeting.StartTargeting(Card, controller, true);
            }
        }


        /// <summary>
        /// Ends drag operation.
        /// <br/>
        /// Handles returning card to original position, discarding, or releasing targeting.
        /// </summary>
        public void OnEndDrag(PointerEventData eventData)
        {
            Rect.localScale = originalScale;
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

        /// <summary>
        /// Sets whether the card is visually selected.
        /// </summary>
        /// <param name="selected">True if selected, false otherwise.</param>
        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            UpdateVisual();
        }

        /// <summary>
        /// Determines if the card is currently dragged above the hand area.
        /// </summary>
        private bool IsAboveHand()
        {
            return Rect.anchoredPosition.y > ((RectTransform)controller.transform).rect.yMax;
        }

        /// <summary>
        /// Determines if the card is over the discard drop zone.
        /// </summary>
        private bool IsOverDiscard()
        {
            if (controller.Input.IsGamepadAim) return false;

            return RectTransformUtility.RectangleContainsScreenPoint(
                controller.DiscardView.DropZone,
                controller.Input.Aim);
        }

        /// <summary>
        /// Updates visuals based on the card's state and type.
        /// </summary>
        private void UpdateVisual()
        {
            icon.sprite = Card.Definition.Icon;
            background.color = Card.Definition.GetCardColor();

            // Update cost using current context
            costIndicator.text = controller.CardSystem.CostSystem
                .GetCost(controller.CardSystem.BuildContext(Card, default))
                .ToString();

            // TODO
        }

        /// <summary>
        /// Responds to changes in the card's block state.
        /// <br/>
        /// Clears selection if the card becomes blocked.
        /// </summary>
        private void OnBlockChanged(CardInstance card)
        {
            UpdateVisual();

            if (card.IsBlocked && IsSelected)
                controller.ClearSelection();
        }
    }
}
