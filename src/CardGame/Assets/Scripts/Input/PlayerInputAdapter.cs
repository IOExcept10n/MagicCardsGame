using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Input
{
    public class PlayerInputAdapter : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;

        private Vector2 move;

        public Vector2 Move => move;

        private void OnEnable()
        {
            moveAction.action.Enable();
            jumpAction.action.Enable();
        }

        private void OnDisable()
        {
            moveAction.action.Disable();
            jumpAction.action.Disable();
        }

        private void Update()
        {
            move = moveAction.action.ReadValue<Vector2>();
            if (jumpAction.action.IsPressed())
                move.y = 1;
        }
    }
}
