using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(GroundChecker2D))]
    internal class GroundMovement2D :
        MovementComponent,
        IMovement,
        IJump,
        IDash,
        ITeleport
    {
        private Rigidbody2D body;
        private Collider2D characterCollider;
        private GroundChecker2D groundChecker;

        [SerializeField] private DashParameters dashParameters;
        [SerializeField] private JumpParameters jumpParameters;
        [SerializeField] private LayerMask obstacleMask;

        // state
        private float desiredX;

        private bool jumpRequested;
        private float lastJumpInputTime;
        private float lastGroundedTime;
        private float lastJumpTime;

        private bool isDashing;
        private float dashEndTime;
        private float lastDashTime;
        private bool groundLanded;

        #region Properties

        public DashParameters DashParameters => dashParameters;
        public JumpParameters JumpParameters => jumpParameters;

        public bool CanJump
        {
            get
            {
                var jump = GetStats<JumpStats>();
                return Time.time <= lastGroundedTime + jump.coyoteTime;
            }
        }

        public bool CanDash
        {
            get
            {
                var dash = GetStats<DashStats>();
                return Time.time >= lastDashTime + dash.cooldown && !isDashing;
            }
        }

        public override bool IsMoving => Mathf.Abs(desiredX) > 0;

        public override int HorizontalDirection => (int)Mathf.Sign(desiredX); // Add epsilon so no zero sign

        #endregion Properties

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            body = GetComponent<Rigidbody2D>();
            characterCollider = GetComponent<Collider2D>();
            groundChecker = GetComponent<GroundChecker2D>();

            body.gravityScale = 0f;
        }

        protected override void ConfigureParams(IMovementParamsBuilder builder)
        {
            base.ConfigureParams(builder);
            builder.Use(dashParameters)
                   .Use(jumpParameters);
        }

        #region Intent

        public override void Move(Vector2 direction)
        {
            desiredX = Mathf.Clamp(direction.x, -1f, 1f);

            if (direction.y > 0f)
                RequestJump();
        }

        public void RequestJump()
        {
            jumpRequested = true;
            lastJumpInputTime = Time.time;
        }

        public void RestoreJump()
        {
            lastGroundedTime = Time.time;
            lastJumpTime = -1;
        }

        #endregion Intent

        #region Physics

        private void FixedUpdate()
        {
            UpdateGrounded();
            if (Character.ControlLock.IsMovementAllowed)
            {
                HandleHorizontalMovement();
                HandleJump();
                HandleDash();
            }
            ApplyJumpGravity();
        }

        private void UpdateGrounded()
        {
            if (groundChecker != null)
            {
                if (groundChecker.IsGrounded)
                {
                    lastGroundedTime = Time.time;
                    if (!groundLanded)
                    {
                        groundLanded = true;
                        BroadcastEvent(new LandedEvent(gameObject, Mathf.Abs(body.linearVelocityY)));
                    }
                }
                else
                {
                    groundLanded = false;
                }
            }
        }

        private void HandleHorizontalMovement()
        {
            if (isDashing)
                return;

            var move = GetStats<MovementStats>();

            if (move.maxSpeed <= 0f)
                return;

            float targetSpeed = desiredX * move.maxSpeed;
            float speedDiff = targetSpeed - body.linearVelocity.x;

            float accel = Mathf.Abs(targetSpeed) > 0.01f
                ? move.acceleration
                : move.deceleration;

            float force = speedDiff * accel;
            body.AddForce(Vector2.right * force);
        }

        private void HandleJump()
        {
            if (!jumpRequested || isDashing)
                return;

            var jump = GetStats<JumpStats>();

            bool buffered = Time.time <= lastJumpInputTime + jump.jumpBufferTime;
            bool coyote = Time.time <= lastGroundedTime + jump.coyoteTime;
            bool inJumpWindow = Time.time <= lastJumpTime + jump.delayBetweenJumps;

            if (!buffered || !coyote || inJumpWindow)
            {
                return;
            }

            float jumpVelocity = CalculateJumpVelocity(jump);

            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                jumpVelocity
            );

            jumpRequested = false;
            lastJumpInputTime = -1f;
            lastJumpTime = Time.time;
            BroadcastEvent(new JumpStartedEvent(gameObject));
        }

        private void ApplyJumpGravity()
        {
            if (isDashing)
            {
                var dashStats = GetStats<DashStats>();
                if (dashStats.disableGravity)
                    return;
            }

            var jump = GetStats<JumpStats>();

            float gravity = CalculateJumpGravity(jump);

            if (body.linearVelocity.y < 0)
                gravity *= jump.fallMultiplier;
            else if (body.linearVelocity.y > 0 && !jumpRequested)
                gravity *= jump.lowJumpMultiplier;

            body.linearVelocity += gravity * Time.fixedDeltaTime * Vector2.up;

            if (body.linearVelocity.y < -jump.maxFallSpeed)
                body.linearVelocity = new Vector2(
                    body.linearVelocity.x,
                    -jump.maxFallSpeed
                );

            jumpRequested = false;
        }

        private float CalculateJumpVelocity(JumpStats jump)
        {
            float time = Mathf.Max(0.15f, jump.timeToApex);
            return (2f * jump.jumpHeight) / time;
        }

        private float CalculateJumpGravity(JumpStats jump)
        {
            float time = Mathf.Max(0.15f, jump.timeToApex);
            return (-2f * jump.jumpHeight) / (time * time);
        }

        #endregion Physics

        #region Dash

        public void Dash(Vector2 direction)
        {
            if (!CanDash)
                return;

            var dash = GetStats<DashStats>();

            isDashing = true;
            dashEndTime = Time.time + dash.duration;
            lastDashTime = Time.time;

            if (dash.disableGravity)
                body.gravityScale = 0f;

            body.linearVelocity = direction.normalized * dash.speed;
            BroadcastEvent(new DashStartedEvent(gameObject, direction.normalized));
        }

        private void HandleDash()
        {
            if (!isDashing)
                return;

            if (Time.time >= dashEndTime)
            {
                isDashing = false;
                body.gravityScale = 1f;
                body.linearVelocity = Vector2.zero;
            }
        }

        #endregion Dash

        #region Teleport

        public bool CanTeleport(Vector2 worldPosition)
        {
            if (characterCollider == null)
                return false;

            return !IsOverlappingAt(worldPosition);
        }

        private bool IsOverlappingAt(Vector2 position)
        {
            if (characterCollider is CapsuleCollider2D capsule)
            {
                return Physics2D.OverlapCapsule(
                    position + capsule.offset,
                    capsule.size,
                    capsule.direction,
                    0f,
                    obstacleMask
                );
            }

            if (characterCollider is BoxCollider2D box)
            {
                return Physics2D.OverlapBox(
                    position + box.offset,
                    box.size,
                    0f,
                    obstacleMask
                );
            }

            if (characterCollider is CircleCollider2D circle)
            {
                return Physics2D.OverlapCircle(
                    position + circle.offset,
                    circle.radius,
                    obstacleMask
                );
            }

            Debug.LogWarning($"Teleport check not implemented for {characterCollider.GetType()}");
            return true;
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

        #endregion Teleport

        #region Gizmos

        private void OnDrawGizmos()
        {
            if (jumpRequested)
            {
                // Set the color for Gizmos
                Gizmos.color = Color.red;

                // Draw an arrow upwards
                Vector3 arrowStart = transform.position + new Vector3(0, 1, 0); // Start position for the arrow
                Vector3 arrowEnd = transform.position + new Vector3(0, 2, 0); // End position for the arrow

                // Draw arrow line
                Gizmos.DrawLine(arrowStart, arrowEnd);

                // Draw arrowhead
                DrawArrowHead(arrowEnd, new Vector3(0.1f, 0.2f, 0)); // Small size for arrowhead
            }
        }

        private void DrawArrowHead(Vector3 position, Vector3 size)
        {
            // Calculate points for the arrowhead
            Vector3 right = Quaternion.Euler(0, 0, 45) * (position - (position + Vector3.up));
            Vector3 left = Quaternion.Euler(0, 0, -45) * (position - (position + Vector3.up));

            // Draw the arrowhead lines
            Gizmos.DrawLine(position, position + right * size.x);
            Gizmos.DrawLine(position, position + left * size.x);
        }

        #endregion Gizmos
    }
}
