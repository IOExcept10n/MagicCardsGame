using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    [Serializable]
    public enum HandAlignment
    {
        Center,
        Left,
        Right,
        Stretch
    }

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
        [SerializeField] private float cardSpacing = 80f;
        [SerializeField] private float rotationFactor = 0.5f;
        [SerializeField] private float selectedLift = 40f;
        [SerializeField] private HandAlignment alignment = HandAlignment.Center;

        private readonly List<CardView> activeViews = new();

        /// <summary>
        /// Rebuilds the hand view by instantiating a card view for each card in the given hand.
        /// </summary>
        /// <param name="hand">Hand collection to render.</param>
        public void Rebuild(Hand hand)
        {
            CardInstance previouslySelected = null;
            foreach (var view in activeViews)
            {
                if (view.IsSelected)
                {
                    previouslySelected = view.Card;
                    break;
                }
            }

            Clear();

            foreach (var card in hand)
            {
                var view = Instantiate(cardPrefab, container);
                view.Inject(controller);
                view.Bind(card);
                if (card == previouslySelected)
                    view.SetSelected(true);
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

        private void Layout()
        {
            int count = activeViews.Count;
            if (count == 0) return;

            float step;
            float start;

            if (alignment == HandAlignment.Stretch)
            {
                step = count > 1 ? totalArc / (count - 1) : 0f;
                start = -totalArc * 0.5f;
            }
            else
            {
                // Convert pixel spacing to degrees along the arc
                step = count > 1
                    ? 2f * Mathf.Asin(Mathf.Clamp(cardSpacing * 0.5f / radius, -1f, 1f)) * Mathf.Rad2Deg
                    : 0f;
                float usedArc = step * (count - 1);

                start = alignment switch
                {
                    HandAlignment.Left   => -totalArc * 0.5f,
                    HandAlignment.Right  => totalArc * 0.5f - usedArc,
                    _                    => -usedArc * 0.5f,  // Center
                };
            }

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
