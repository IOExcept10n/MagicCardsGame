using MIDIFrogs.CardGame.Assets.Scripts.UI.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace MIDIFrogs.CardGame.Assets.Scripts.Input
{
    public class CardInputAdapter : MonoBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private InputActionAsset inputAsset;

        private InputActionMap map;

        private InputAction aimAction;
        private InputAction castAction;
        private InputAction cancelAction;
        private InputAction nextAction;
        private InputAction prevAction;
        private InputAction numberAction;
        private InputAction discardHoldAction;

        public Vector2 Aim { get; private set; }
        public bool CastPressed { get; private set; }
        public bool CancelPressed { get; private set; }
        public bool NextCardPressed { get; private set; }
        public bool PrevCardPressed { get; private set; }
        public int? NumberPressed { get; private set; }
        public bool DiscardHeld { get; private set; }

        public bool IsGamepadAim { get; private set; }

        private void Awake()
        {
            map = inputAsset.FindActionMap("CardUI");

            aimAction = map.FindAction("Aim");
            castAction = map.FindAction("Cast");
            cancelAction = map.FindAction("Cancel");
            nextAction = map.FindAction("NextCard");
            prevAction = map.FindAction("PrevCard");
            numberAction = map.FindAction("NumberSelect");
            discardHoldAction = map.FindAction("DiscardHold");
        }

        private void OnEnable()
        {
            map.Enable();
            playerInput.onControlsChanged += OnControlsChanged;
        }

        private void OnDisable()
        {
            map.Disable();
            playerInput.onControlsChanged -= OnControlsChanged;
        }

        private void OnControlsChanged(PlayerInput input)
        {
            UpdateControlScheme();
            ControlSchemeService.Notify(input);
        }

        private void UpdateControlScheme()
        {
            string scheme = playerInput.currentControlScheme;
            Debug.Log($"Scheme updated to {scheme}.");

            IsGamepadAim = scheme != null && scheme.Contains("Gamepad");
        }

        private void Update()
        {
            Aim = aimAction.ReadValue<Vector2>();

            CastPressed = castAction.WasPressedThisFrame();
            CancelPressed = cancelAction.WasPressedThisFrame();
            NextCardPressed = nextAction.WasPressedThisFrame();
            PrevCardPressed = prevAction.WasPressedThisFrame();

            DiscardHeld = discardHoldAction.IsPressed();

            if (numberAction.WasPressedThisFrame())
            {
                int value = (int)numberAction.ReadValue<float>();
                NumberPressed = value;
            }
            else
            {
                NumberPressed = null;
            }
        }
    }
}
