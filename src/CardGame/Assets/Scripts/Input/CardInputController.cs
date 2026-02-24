using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Input
{
    public class CardInputController : MonoBehaviour
    {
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

        public bool IsGamepadAim =>
            Gamepad.current != null &&
            Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.01f;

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
        }

        private void OnDisable()
        {
            map.Disable();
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
