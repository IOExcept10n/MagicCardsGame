using System;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Controls
{
    public class InteractiveRebindController : MonoBehaviour
    {
        [SerializeField] private GameObject listeningOverlay;

        private InputActionRebindingExtensions.RebindingOperation current;

        public void StartRebind(InputBindingEntry entry, string scheme, Action onComplete)
        {
            if (entry == null) return;
            CancelCurrent();

            entry.Action.Disable();

            current = entry.Action
                .PerformInteractiveRebinding(entry.BindingIndex)
                .WithBindingGroup(scheme)
                .WithControlsExcluding("<Mouse>/leftButton")
                .WithControlsExcluding("<Mouse>/rightButton")
                .WithControlsExcluding("<Mouse>/middleButton")
                .WithControlsExcluding("<Mouse>/forwardButton")
                .WithControlsExcluding("<Mouse>/backButton")
                .WithControlsExcluding("<Pointer>/position")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnMatchWaitForAnother(0.05f)
                .OnComplete(_ => Finish(entry, onComplete))
                .OnCancel(_ => Finish(entry, onComplete));

            if (listeningOverlay != null) listeningOverlay.SetActive(true);
            current.Start();
        }

        private void Finish(InputBindingEntry entry, Action onComplete)
        {
            current?.Dispose();
            current = null;
            entry.Action.Enable();
            if (listeningOverlay != null) listeningOverlay.SetActive(false);
            onComplete?.Invoke();
        }

        private void CancelCurrent()
        {
            if (current == null) return;
            current.Cancel();
            current.Dispose();
            current = null;
        }

        private void OnDisable()
        {
            CancelCurrent();
            if (listeningOverlay != null) listeningOverlay.SetActive(false);
        }
    }
}
