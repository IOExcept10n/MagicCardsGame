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

        // input
        private Vector2 cachedInput;
        private float desiredX;

        // jump input reconstruction
        private bool jumpHeld;
        private bool prevJumpHeld;
        private float lastJumpPressedTime;
        private float lastJumpHeldTime;

        // timers
        private float lastGroundedTime;
        private float lastJumpTime;

        // dash
        private bool isDashing;
        private float dashEndTime;
        private float lastDashTime;

        private bool groundLanded;

        private const float JumpThreshold = 0.5f;

        #region Properties

        public DashParameters DashParameters => dashParameters;
        public JumpParameters JumpParameters => jumpParameters;

        public bool CanJump
        {
            get
            {
                var jump = GetStats<JumpStats>();
                return Time.fixedTime <= lastGroundedTime + jump.coyoteTime;
            }
        }

        public bool CanDash
        {
            get
            {
                var dash = GetStats<DashStats>();
                return Time.fixedTime >= lastDashTime + dash.cooldown && !isDashing;
            }
        }

        public override bool IsMoving => Mathf.Abs(desiredX) > 0;
        public override int HorizontalDirection => (int)Mathf.Sign(desiredX);

        #endregion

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

        #region Input

        public override void Move(Vector2 direction)
        {
            cachedInput = direction;
        }

        public void RequestJump()
        {
            lastJumpPressedTime = Time.fixedTime;
        }

        public void RestoreJump()
        {
            lastGroundedTime = Time.fixedTime;
            lastJumpTime = -1f;
        }

        private void ProcessInput()
        {
            desiredX = Mathf.Clamp(cachedInput.x, -1f, 1f);

            bool currentHeld = cachedInput.y > JumpThreshold;

            // edge detection
            if (currentHeld && (!prevJumpHeld || groundLanded))
            {
                RequestJump();
            }

            if (currentHeld)
                lastJumpHeldTime = Time.fixedTime;

            var jump = GetStats<JumpStats>();

            jumpHeld = Time.fixedTime <= lastJumpHeldTime + jump.jumpHoldGraceTime;

            prevJumpHeld = currentHeld;
        }

        #endregion

        private void FixedUpdate()
        {
            ProcessInput();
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
            if (groundChecker == null) return;

            if (groundChecker.IsGrounded)
            {
                lastGroundedTime = Time.fixedTime;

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

        #region Movement

        private void HandleHorizontalMovement()
        {
            if (isDashing) return;

            var move = GetStats<MovementStats>();
            if (move.maxSpeed <= 0f) return;

            float targetSpeed = desiredX * move.maxSpeed;

            float accel = Mathf.Abs(targetSpeed) > 0.01f
                ? move.acceleration
                : move.deceleration;

            float newVelX = Mathf.MoveTowards(
                body.linearVelocity.x,
                targetSpeed,
                accel * Time.fixedDeltaTime
            );

            float clampedX = Mathf.Clamp(newVelX, -move.maxSpeed, move.maxSpeed);

            body.linearVelocity = new Vector2(clampedX, body.linearVelocity.y);
        }

        #endregion

        #region Jump

        private void HandleJump()
        {
            if (isDashing) return;

            var jump = GetStats<JumpStats>();

            if (jump.jumpHeight == 0)
                return;

            bool buffered = Time.fixedTime <= lastJumpPressedTime + jump.jumpBufferTime;
            bool coyote = Time.fixedTime <= lastGroundedTime + jump.coyoteTime;
            bool delay = lastJumpTime > 0 &&
                         Time.fixedTime <= lastJumpTime + jump.delayBetweenJumps;

            if (!buffered || !coyote || delay)
                return;

            float jumpVelocity = CalculateJumpVelocity(jump);

            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                jumpVelocity
            );

            lastJumpPressedTime = -1f;
            lastJumpTime = Time.fixedTime;

            BroadcastEvent(new JumpStartedEvent(gameObject));
        }

        private void ApplyJumpGravity()
        {
            if (isDashing)
                return;

            var jump = GetStats<JumpStats>();

            float gravity;
            
            if (jump.jumpHeight == 0)
            {
                gravity = Physics2D.gravity.y;
            }
            else
            {
                gravity = CalculateJumpGravity(jump);
            }


            if (body.linearVelocity.y < 0)
            {
                gravity *= jump.fallMultiplier;
            }
            else if (body.linearVelocity.y > 0 && !jumpHeld)
            {
                gravity *= jump.lowJumpMultiplier;
            }

            body.linearVelocity += Vector2.up * gravity * Time.fixedDeltaTime;

            if (body.linearVelocity.y < -jump.maxFallSpeed)
            {
                body.linearVelocity = new Vector2(
                    body.linearVelocity.x,
                    -jump.maxFallSpeed
                );
            }
        }

        private float CalculateJumpVelocity(JumpStats jump)
        {
            float t = Mathf.Max(0.15f, jump.timeToApex);
            return (2f * jump.jumpHeight) / t;
        }

        private float CalculateJumpGravity(JumpStats jump)
        {
            float t = Mathf.Max(0.15f, jump.timeToApex);
            return (-2f * jump.jumpHeight) / (t * t);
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

            if (dash.disableGravity)
                body.gravityScale = 0f;

            body.linearVelocity = direction.normalized * dash.speed;

            BroadcastEvent(new DashStartedEvent(gameObject, direction.normalized));
        }

        private void HandleDash()
        {
            if (!isDashing) return;

            if (Time.fixedTime >= dashEndTime)
            {
                isDashing = false;
                body.gravityScale = 1f;
                body.linearVelocity = Vector2.zero;
            }
        }

        #endregion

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

        #endregion

        #region Gizmos

        private void OnDrawGizmos()
        {
            DrawInputGizmo();
        }

        private void DrawInputGizmo()
        {
            // чтобы не рисовать нулевой вектор
            if (cachedInput.sqrMagnitude < 0.001f)
                return;

            Vector3 origin = transform.position;
            Vector3 dir = new Vector3(cachedInput.x, cachedInput.y, 0f).normalized;

            float length = 1.5f;

            Vector3 end = origin + dir * length;

            // линия
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin, end);

            // наконечник стрелки
            float headSize = 0.25f;

            Vector3 right = Quaternion.Euler(0, 0, 25) * -dir;
            Vector3 left = Quaternion.Euler(0, 0, -25) * -dir;

            Gizmos.DrawLine(end, end + right * headSize);
            Gizmos.DrawLine(end, end + left * headSize);
        }

        #endregion
    }
}