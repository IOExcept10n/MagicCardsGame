using System;
using System.Collections.Generic;
using System.Text;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive;
using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Overlay
{
    public class WorldInteractionUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Camera worldCamera;
        [SerializeField] private RectTransform root;
        [SerializeField] private TMP_Text label;

        [Header("Input")]
        [SerializeField] private PlayerInteractionInputAdapter interactionAdapter;
        [SerializeField] private InputBindingResolver inputResolver;

        private IInteractable current;
        private PlayerInteractor interactor;

        public void Bind(PlayerInteractor interactor)
        {
            this.interactor = interactor;
            interactor.OnCurrentChanged += SetTarget;
            SetTarget(interactor.Current);
        }

        private void SetTarget(IInteractable interactable)
        {
            current = interactable;

            if (current == null)
            {
                root.gameObject.SetActive(false);
                return;
            }

            var key = inputResolver.GetBindingDisplay(InputActionType.Interact);

            label.text = string.Format(current.GetPrompt(), key);

            root.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (current == null || interactor == null)
                return;
            if (ModalStateService.IsBlocked)
                return;
            if (interactionAdapter.InteractPressed)
                interactor.TryInteract();
        }

        private void LateUpdate()
        {
            if (ModalStateService.IsBlocked)
            {
                root.gameObject.SetActive(false);
                return;
            }

            if (current == null)
                return;

            var worldPos = current.Anchor;
            var screenPos = worldCamera.WorldToScreenPoint(worldPos);
            screenPos += Vector3.up * 40f;

            root.position = screenPos;
        }
    }
}
