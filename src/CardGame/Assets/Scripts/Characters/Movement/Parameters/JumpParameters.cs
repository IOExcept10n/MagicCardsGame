using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    [CreateAssetMenu(menuName = "Movement/Jump Settings")]
    class JumpParameters : ParametersBase, IMovementParameters<JumpStats>
    {
        [Range(0.5f, 10f)]
        [SerializeField] private float jumpHeight;

        [Range(0.1f, 1f)]
        [SerializeField] private float timeToApex;

        [Range(1f, 5f)]
        [SerializeField] private float fallMultiplier;

        [Range(1f, 5f)]
        [SerializeField] private float lowJumpMultiplier;

        [Header("Coyote / Buffer")]
        [Range(0f, 0.3f)]
        [SerializeField] private float coyoteTime;

        [Range(0f, 0.3f)]
        [SerializeField] private float jumpBufferTime;

        public float JumpHeight { get => jumpHeight; set => jumpHeight = value; }
        public float TimeToApex { get => timeToApex; set => timeToApex = value; }
        public float FallMultiplier { get => fallMultiplier; set => fallMultiplier = value; }
        public float LowJumpMultiplier { get => lowJumpMultiplier; set => lowJumpMultiplier = value; }
        public float CoyoteTime { get => coyoteTime; set => coyoteTime = value; }
        public float JumpBufferTime { get => jumpBufferTime; set => jumpBufferTime = value; }

        public JumpStats Stats => new()
        {
            jumpHeight = JumpHeight,
            timeToApex = TimeToApex,
            fallMultiplier = FallMultiplier,
            lowJumpMultiplier = LowJumpMultiplier,
            coyoteTime = CoyoteTime,
            jumpBufferTime = JumpBufferTime
        };
    }

    [Serializable]
    public struct JumpStats : IMovementStats<JumpStats>
    {
        [Range(0.5f, 10f)]
        public float jumpHeight;

        [Range(0.1f, 1f)]
        public float timeToApex;

        [Range(1f, 5f)]
        public float fallMultiplier;

        [Range(1f, 5f)]
        public float lowJumpMultiplier;

        [Range(0f, 0.3f)]
        public float coyoteTime;

        [Range(0f, 0.3f)]
        public float jumpBufferTime;
    }
}
