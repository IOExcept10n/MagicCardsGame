using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    [CreateAssetMenu(menuName = "Movement/Jump Settings")]
    class JumpParameters : ParametersBase, IMovementParameters<JumpStats>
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

        [Header("Gravity Multipliers")]
        [Range(1f, 5f)][SerializeField] private float fallMultiplier;
        [Range(0.5f, 2f)][SerializeField] private float lowJumpMultiplier;

        [Header("Safety")]
        [Tooltip("Max downward speed")]
        [SerializeField]
        private float maxFallSpeed;

        public float JumpHeight { get => jumpHeight; set => jumpHeight = value; }
        public float TimeToApex { get => timeToApex; set => timeToApex = value; }
        public float FallMultiplier { get => fallMultiplier; set => fallMultiplier = value; }
        public float LowJumpMultiplier { get => lowJumpMultiplier; set => lowJumpMultiplier = value; }
        public float CoyoteTime { get => coyoteTime; set => coyoteTime = value; }
        public float JumpBufferTime { get => jumpBufferTime; set => jumpBufferTime = value; }
        public float MaxFallSpeed { get => maxFallSpeed; set => maxFallSpeed = value; }

        public JumpStats Stats => new()
        {
            jumpHeight = JumpHeight,
            timeToApex = TimeToApex,
            fallMultiplier = FallMultiplier,
            lowJumpMultiplier = LowJumpMultiplier,
            coyoteTime = CoyoteTime,
            jumpBufferTime = JumpBufferTime,
            maxFallSpeed = maxFallSpeed,
        };
    }

    [Serializable]
    public struct JumpStats : IMovementStats<JumpStats>
    {
        [Header("Jump Shape")]
        [Min(0.1f)] public float jumpHeight;

        [Tooltip("Time to reach apex (seconds)")]
        [Range(0.15f, 1.0f)]
        public float timeToApex;

        [Header("Assist")]
        [Range(0f, 0.3f)] public float coyoteTime;
        [Range(0f, 0.3f)] public float jumpBufferTime;

        [Header("Gravity Multipliers")]
        [Range(1f, 5f)] public float fallMultiplier;
        [Range(0.5f, 2f)] public float lowJumpMultiplier;

        [Header("Safety")]
        [Tooltip("Max downward speed")]
        public float maxFallSpeed;
    }
}
