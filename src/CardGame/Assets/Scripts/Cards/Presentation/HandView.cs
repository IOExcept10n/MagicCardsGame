using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Handles the visual representation and layout of a player's hand of cards.
    /// </summary>
    public class HandView : MonoBehaviour
    {
        [SerializeField] private CardView cardPrefab;
        [SerializeField] private RectTransform container;
        [SerializeField] private CardPanelController controller;

        [Header("Layout")]
        [SerializeField] private float radius = 400f;
        [SerializeField] private float totalArc = 60f;
        [SerializeField] private float rotationFactor = 0.5f;
        [SerializeField] private float selectedLift = 40f;

        private readonly List<CardView> activeViews = new();

        /// <summary>
        /// Rebuilds the hand view by instantiating a card view for each card in the given hand.
        /// </summary>
        /// <param name="hand">Hand collection to render.</param>
        public void Rebuild(Hand hand)
        {
            Clear();

            foreach (var card in hand)
            {
                var view = Instantiate(cardPrefab, container);
                view.Inject(controller);
                view.Bind(card);
                activeViews.Add(view);
            }

            Layout();
        }

        /// <summary>
        /// Sets the selected card visually.
        /// </summary>
        /// <param name="card">Card instance to select.</param>
        public void SetSelected(CardInstance card)
        {
            foreach (var view in activeViews)
                view.SetSelected(view.Card == card);

            Layout();
        }

        /// <summary>
        /// Clears all card selection.
        /// </summary>
        public void ClearSelection()
        {
            foreach (var view in activeViews)
                view.SetSelected(false);

            Layout();
        }

        /// <summary>
        /// Arranges cards in an arc layout.
        /// <br/>
        /// Selected cards are lifted visually, and rotation is applied based on <see cref="rotationFactor"/>.
        /// </summary>
        /// <remarks>
        /// The arc layout parameters:
        /// <list type="bullet">
        /// <item><description><see cref="radius"/> – distance from center</description></item>
        /// <item><description><see cref="totalArc"/> – total angular spread of the hand</description></item>
        /// <item><description><see cref="rotationFactor"/> – rotation applied to each card</description></item>
        /// <item><description><see cref="selectedLift"/> – vertical lift for the selected card</description></item>
        /// </list>
        /// </remarks>
        private void Layout()
        {
            int count = activeViews.Count;
            if (count == 0) return;

            float step = count > 1 ? totalArc / (count - 1) : 0f;
            float start = -totalArc * 0.5f;

            for (int i = 0; i < count; i++)
            {
                float angle = start + step * i;
                float rad = angle * Mathf.Deg2Rad;

                var view = activeViews[i];
                var rt = view.Rect;

                float x = Mathf.Sin(rad) * radius;
                float y = Mathf.Cos(rad) * radius - radius;

                if (view.IsSelected)
                    y += selectedLift;

                rt.anchoredPosition = new Vector2(x, y);
                rt.localRotation = Quaternion.Euler(0, 0, -angle * rotationFactor);
            }
        }

        /// <summary>
        /// Destroys all active card views and clears the list.
        /// </summary>
        private void Clear()
        {
            foreach (var view in activeViews)
                Destroy(view.gameObject);

            activeViews.Clear();
        }
    }
}
