using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles;
using MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles.ConnectColors;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Puzzles.ConnectColors
{
    public class ConnectColorsPuzzle : MonoBehaviour, IPuzzle, IConnectColorsPuzzle,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform dragArea;
        [SerializeField] private TMP_Text status;
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private Image[] anchors;

        private List<ConnectColorsPuzzleConfig.Pair> pairs;
        private float tolerance;
        private int targetIndex;
        private bool waitingForB;
        private bool dragging;
        private bool finished;

        public event Action OnSucceeded;
        public event Action OnFailed;

        public void Configure(IReadOnlyList<ConnectColorsPuzzleConfig.Pair> orderedPairs, float touchTolerance)
        {
            pairs = new List<ConnectColorsPuzzleConfig.Pair>(orderedPairs);
            tolerance = touchTolerance;
        }

        public void Begin()
        {
            targetIndex = 0;
            waitingForB = false;
            dragging = false;
            finished = false;

            if (anchors != null)
            {
                for (int i = 0; i < anchors.Length; i++)
                {
                    if (anchors[i] == null) continue;
                    if (i < pairs.Count)
                    {
                        anchors[i].gameObject.SetActive(true);
                        anchors[i].color = pairs[i].color;
                    }
                    else
                    {
                        anchors[i].gameObject.SetActive(false);
                    }
                }
            }

            if (lineRenderer != null) lineRenderer.positionCount = 0;
            if (status != null) status.text = "Connect the pairs in order.";
        }

        public void Cancel()
        {
            if (finished) return;
            finished = true;
            OnFailed?.Invoke();
            Destroy(gameObject);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (finished || pairs == null || pairs.Count == 0) return;

            var localPoint = ToLocal(eventData);
            if (NearPoint(localPoint, pairs[targetIndex].a))
            {
                dragging = true;
                waitingForB = true;
                if (lineRenderer != null)
                {
                    lineRenderer.positionCount = 1;
                    lineRenderer.SetPosition(0, ToWorld(pairs[targetIndex].a));
                }
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (finished || !dragging) return;

            var localPoint = ToLocal(eventData);
            if (lineRenderer != null && lineRenderer.positionCount > 0)
            {
                if (lineRenderer.positionCount < 2) lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, ToWorld(localPoint));
            }

            if (waitingForB && NearPoint(localPoint, pairs[targetIndex].b))
            {
                waitingForB = false;
                targetIndex++;

                if (targetIndex >= pairs.Count)
                {
                    Finish(true);
                }
                else if (lineRenderer != null)
                {
                    lineRenderer.positionCount = 0;
                }
            }
            else
            {
                for (int i = 0; i < pairs.Count; i++)
                {
                    if (i == targetIndex) continue;
                    if (NearPoint(localPoint, pairs[i].a) || NearPoint(localPoint, pairs[i].b))
                    {
                        Finish(false);
                        return;
                    }
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (finished) return;
            dragging = false;
            if (waitingForB)
            {
                Finish(false);
            }
        }

        private void Finish(bool success)
        {
            finished = true;
            dragging = false;
            if (status != null) status.text = success ? "Solved!" : "Failed.";

            if (success) OnSucceeded?.Invoke();
            else OnFailed?.Invoke();

            Destroy(gameObject, 0.6f);
        }

        private Vector2 ToLocal(PointerEventData eventData)
        {
            if (dragArea == null) return eventData.position;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(dragArea, eventData.position, eventData.pressEventCamera, out var local);
            return local;
        }

        private Vector3 ToWorld(Vector2 local)
        {
            if (dragArea == null) return local;
            return dragArea.TransformPoint(local);
        }

        private bool NearPoint(Vector2 a, Vector2 b) => Vector2.Distance(a, b) <= tolerance;
    }
}
