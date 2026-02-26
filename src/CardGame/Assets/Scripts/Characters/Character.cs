using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    [RequireComponent(typeof(MovementComponent))]
    [RequireComponent(typeof(FeedbackController))]
    public class Character : MonoBehaviour, ITargetable
    {
        private FeedbackController feedback;
        private readonly GameplayEventBus events = new();
        private readonly CombatContext combat = new();

        // HACK
        private GroundMovement2D movement;
        private SkillComponent skills;
        [SerializeField] private SkillDefinition debugSkillToUse;
        [SerializeField] private bool isPlayer = true;

        public GameplayEventBus Events => events;
        public FeedbackController Feedback => feedback;
        public CombatContext CombatContext => combat;
        public MovementComponent Movement => movement;

        public Transform Transform => transform;

        public bool IsAlive => true;

        private void Awake()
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

        private void Update()
        {
            if (!isPlayer)
                return;
            Vector3 direction = default;

            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
                direction += Vector3.left;
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
                direction += Vector3.right;
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
                direction += Vector3.up;
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
                direction += Vector3.down;

            if (direction == default && Gamepad.current != null)
            {
                direction = Gamepad.current.leftStick.value;
            }

            movement.Move(direction.normalized);

            if (Keyboard.current.spaceKey.isPressed && movement.CanJump)
                movement.RequestJump();
/*
            var mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            var mouseDirection = (mousePosition - transform.position).normalized;*/

            //if (Mouse.current.rightButton.isPressed && movement.CanDash)
            //    movement.Dash(mouseDirection);

            //if (Mouse.current.leftButton.wasPressedThisFrame && movement.CanTeleport(mousePosition))
            //{
            //    Debug.Log("Teleporting to " + mousePosition);
            //    movement.Teleport(mousePosition);
            //}

            /*var ctx = new SkillContext()
            {
                Direction = direction,
                Source = this,
                Target = null,
                WorldPoint = mousePosition,
            };*/

            //if (Keyboard.current.fKey.wasPressedThisFrame && skills.CanUseSkill(debugSkillToUse, ctx))
            //{
            //    skills.UseSkill(debugSkillToUse, ctx);
            //}
        }

        public T Get<T>()
        {
            // HACK:
            if (typeof(T) == typeof(SkillComponent))
            {
                return (T)(object)skills;
            }
            return default;
        }
    }
}
