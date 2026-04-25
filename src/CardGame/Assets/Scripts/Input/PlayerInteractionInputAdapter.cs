using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Input
{
    public class PlayerInteractionInputAdapter : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputAsset;

        private InputActionMap map;

        private InputAction interactAction;
        private InputAction inventoryAction;
        private InputAction pauseAction;
        private InputAction backAction;
        private InputAction prevAction;
        private InputAction nextAction;

        public bool InteractPressed { get; private set; }
        public bool InventoryPressed { get; private set; }
        public bool PausePressed { get; private set; }
        public bool BackPressed { get; private set; }
        public bool PrevTabPressed { get; private set; }
        public bool NextTabPressed { get; private set; }

        private void Awake()
        {
            map = inputAsset.FindActionMap("Player");

            interactAction = map.FindAction("Interact");
            inventoryAction = map.FindAction("Inventory");
            pauseAction = map.FindAction("Pause");
            backAction = map.FindAction("Back");
            prevAction = map.FindAction("Previous");
            nextAction = map.FindAction("Next");
        }

        private void OnEnable() => map.Enable();
        private void OnDisable() => map.Disable();

        private void Update()
        {
            InteractPressed = interactAction.WasPressedThisFrame();
            InventoryPressed = inventoryAction.WasPressedThisFrame();
            PausePressed = pauseAction.WasPressedThisFrame();
            BackPressed = backAction.WasPressedThisFrame();
            PrevTabPressed = prevAction.WasPressedThisFrame();
            NextTabPressed = nextAction.WasPressedThisFrame();
        }
    }
}
