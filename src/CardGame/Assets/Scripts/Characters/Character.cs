using MIDIFrogs.CardGame.Characters.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using MIDIFrogs.CardGame.Core;
using MIDIFrogs.CardGame.Characters.Feedback;
using MIDIFrogs.CardGame.Characters.Combat.Skills;

namespace MIDIFrogs.CardGame.Characters
{
    [RequireComponent(typeof(MovementComponent))]
    [RequireComponent(typeof(FeedbackController))]
    public class Character : MonoBehaviour
    {
        private FeedbackController feedback;
        private readonly GameplayEventBus events = new();

        // HACK
        private GroundMovement2D movement;
        private SkillComponent skills;
        [SerializeField] private SkillDefinition debugSkillToUse;
        [SerializeField] private bool isPlayer = true;

        public GameplayEventBus Events => events;
        public FeedbackController Feedback => feedback;

        void Awake()
        {
            feedback = GetComponent<FeedbackController>();
            // HACK
            if (isPlayer)
            {
                movement = GetComponent<GroundMovement2D>();
                skills = GetComponent<SkillComponent>();
                skills.AddSkill(debugSkillToUse);
            }
        }

        void Update()
        {
            if (!isPlayer)
                return;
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

            if (Mouse.current.leftButton.wasPressedThisFrame && movement.CanTeleport(mousePosition))
            {
                Debug.Log("Teleporting to " + mousePosition);
                movement.Teleport(mousePosition);
            }

            var ctx = new SkillContext()
            {
                Direction = direction,
                Source = gameObject,
                Target = null,
                WorldPoint = mousePosition,
            };

            if (Keyboard.current.fKey.wasPressedThisFrame && skills.CanUseSkill(debugSkillToUse, ctx))
            {
                skills.UseSkill(debugSkillToUse, ctx);
            }
        }
    }
}
