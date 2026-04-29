using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    [CreateAssetMenu(menuName = "Movement/Jump Settings")]
    public class JumpParameters : ParametersBase, IMovementParameters<JumpStats>
    {
        [Header("Jump Shape")]
        [Min(0.1f)] [SerializeField] private float jumpHeight;

        [Tooltip("Time to reach apex (seconds)")]
        [Range(0.15f, 1.0f)]
        [SerializeField]
        private float timeToApex;

        [Header("Assist")]
        [Range(0f, 1f)][SerializeField] private float coyoteTime;
        [Range(0f, 1f)][SerializeField] private float jumpBufferTime;
        [Range(0f, 3f)][SerializeField] private float delayBetweenJumps;
        [Range(0f, 1f)][SerializeField] private float jumpHoldGraceTime;

        [Header("Gravity Multipliers")]
        [Range(1f, 5f)][SerializeField] private float fallMultiplier;
        [Range(0.5f, 2f)][SerializeField] private float lowJumpMultiplier;

        [Header("Safety")]
        [Tooltip("Max downward speed")]
        [SerializeField]
        private float maxFallSpeed;

        public float JumpHeight => jumpHeight;
        public float TimeToApex => timeToApex;
        public float FallMultiplier => fallMultiplier;
        public float LowJumpMultiplier => lowJumpMultiplier;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;
        public float DelayBetweenJumps => delayBetweenJumps;
        public float MaxFallSpeed => maxFallSpeed;

        public JumpStats Stats => new()
        {
            jumpHeight = JumpHeight,
            timeToApex = TimeToApex,
            fallMultiplier = FallMultiplier,
            lowJumpMultiplier = LowJumpMultiplier,
            coyoteTime = CoyoteTime,
            jumpBufferTime = JumpBufferTime,
            delayBetweenJumps = DelayBetweenJumps,
            maxFallSpeed = maxFallSpeed,
            jumpHoldGraceTime = jumpHoldGraceTime,
        };
    }

    [Serializable]
    public struct JumpStats : IMovementStats
    {
        [Header("Jump Shape")]
        [Min(0.1f)] public float jumpHeight;

        [Tooltip("Time to reach apex (seconds)")]
        [Range(0.15f, 1.0f)]
        public float timeToApex;

        [Header("Assist")]
        [Range(0f, 0.3f)] public float coyoteTime;
        [Range(0f, 0.3f)] public float jumpBufferTime;
        [Range(0f, 3f)] public float delayBetweenJumps;
        [Range(0f, 1f)] public float jumpHoldGraceTime;

        [Header("Gravity Multipliers")]
        [Range(1f, 5f)] public float fallMultiplier;
        [Range(0.5f, 2f)] public float lowJumpMultiplier;

        [Header("Safety")]
        [Tooltip("Max downward speed")]
        public float maxFallSpeed;
    }
}
