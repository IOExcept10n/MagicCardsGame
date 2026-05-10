using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Navigation
{
    public class MenuFocus : MonoBehaviour
    {
        [SerializeField] private GameObject firstSelected;
        [SerializeField] private bool autoSelectOnKeyboardMouse = false;

        public GameObject FirstSelected
        {
            get => firstSelected;
            set => firstSelected = value;
        }

        private void OnEnable()
        {
            ControlSchemeService.OnSchemeChanged += OnSchemeChanged;
            ApplyFocus();
        }

        private void OnDisable()
        {
            ControlSchemeService.OnSchemeChanged -= OnSchemeChanged;
        }

        private void OnSchemeChanged(string _)
        {
            if (isActiveAndEnabled) ApplyFocus();
        }

        public void ApplyFocus()
        {
            if (firstSelected == null) return;
            if (EventSystem.current == null) return;

            bool gamepad = ControlSchemeService.IsGamepad;
            var current = EventSystem.current.currentSelectedGameObject;
            bool nothingSelected = current == null || !current.activeInHierarchy;

            if (gamepad || autoSelectOnKeyboardMouse || nothingSelected)
                EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }
}
