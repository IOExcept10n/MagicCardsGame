using MIDIFrogs.CardGame.Characters.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Characters
{
    [RequireComponent(typeof(MovementComponent))]
    public class Character : MonoBehaviour
    {
        private GroundMovement2D movement;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            movement = GetComponent<GroundMovement2D>();
        }

        // Update is called once per frame
        void Update()
        {
            Vector3 direction = default;

            if (Keyboard.current.leftArrowKey.isPressed)
                direction += Vector3.left;
            if (Keyboard.current.rightArrowKey.isPressed)
                direction += Vector3.right;
            if (Keyboard.current.upArrowKey.isPressed)
                direction += Vector3.up;
            if (Keyboard.current.downArrowKey.isPressed)
                direction += Vector3.down;

            movement.Move(direction.normalized);

            if (Keyboard.current.spaceKey.isPressed && movement.CanJump)
                movement.RequestJump();

            var mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            var mouseDirection = (mousePosition - transform.position).normalized;

            if (Mouse.current.rightButton.isPressed && movement.CanDash)
                movement.Dash(mouseDirection);

            if (Mouse.current.leftButton.isPressed && movement.CanTeleport(mousePosition))
            {
                Debug.Log("Teleporting to " + mousePosition);
                movement.Teleport(mousePosition);
            }
        }
    }
}
