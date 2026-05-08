using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    internal class FlyingMovement2D :
        MovementComponent,
        IMovement,
        IDash,
        ITeleport
    {
        private Rigidbody2D body;

        [SerializeField] private DashParameters dashParameters;
        [SerializeField] private LayerMask obstacleMask;

        private Vector2 input;

        private bool isDashing;
        private float dashEndTime;
        private float lastDashTime;

        #region Properties

        public DashParameters DashParameters => dashParameters;

        public bool CanDash
        {
            get
            {
                var dash = GetStats<DashStats>();
                return Time.fixedTime >= lastDashTime + dash.cooldown && !isDashing;
            }
        }

        public override bool IsMoving => input.sqrMagnitude > 0.01f;

        public override int HorizontalDirection => (int)Mathf.Sign(input.x);

        #endregion

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            body = GetComponent<Rigidbody2D>();

            body.gravityScale = 0f;
        }

        protected override void ConfigureParams(IMovementParamsBuilder builder)
        {
            base.ConfigureParams(builder);
            builder.Use(dashParameters);
        }

        #region Input

        public override void Move(Vector2 direction)
        {
            input = Vector2.ClampMagnitude(direction, 1f);
        }

        #endregion

        private void FixedUpdate()
        {
            if (!Character.ControlLock.IsMovementAllowed)
                return;

            HandleMovement();
            HandleDash();
        }

        #region Movement

        private void HandleMovement()
        {
            if (isDashing)
                return;

            var move = GetStats<MovementStats>();

            Vector2 targetVelocity = input * move.maxSpeed;

            float accel = input.sqrMagnitude > 0.01f
                ? move.acceleration
                : move.deceleration;

            Vector2 newVelocity = Vector2.MoveTowards(
                body.linearVelocity,
                targetVelocity,
                accel * Time.fixedDeltaTime
            );

            body.linearVelocity = Vector2.ClampMagnitude(newVelocity, move.maxSpeed);
        }

        #endregion

        #region Dash

        public void Dash(Vector2 direction)
        {
            if (!CanDash) return;

            var dash = GetStats<DashStats>();

            isDashing = true;
            dashEndTime = Time.fixedTime + dash.duration;
            lastDashTime = Time.fixedTime;

            body.linearVelocity = direction.normalized * dash.speed;

            BroadcastEvent(new DashStartedEvent(gameObject, direction.normalized));
        }

        private void HandleDash()
        {
            if (!isDashing)
                return;

            if (Time.fixedTime >= dashEndTime)
            {
                isDashing = false;
                body.linearVelocity = Vector2.zero;
            }
        }

        #endregion

        #region Teleport

        public bool CanTeleport(Vector2 worldPosition)
        {
            return !Physics2D.OverlapCircle(worldPosition, 0.1f, obstacleMask);
        }

        public void Teleport(Vector2 worldPosition)
        {
            if (!CanTeleport(worldPosition))
                return;

            BroadcastEvent(new TeleportStartedEvent(gameObject, transform.position, worldPosition));
            body.position = worldPosition;
            body.linearVelocity = Vector2.zero;
            BroadcastEvent(new TeleportEndedEvent(gameObject, worldPosition));
        }

        #endregion
    }
}