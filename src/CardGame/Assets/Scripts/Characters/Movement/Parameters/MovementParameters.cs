using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Movement.Parameters
{
    [CreateAssetMenu(menuName = "Movement/Movement Speed Settings")]
    class MovementParameters : ParametersBase, IMovementParameters<MovementStats>
    {
        [Range(0f, 20f)][SerializeField] private float maxSpeed;
        [Range(1f, 200f)][SerializeField] private float acceleration;
        [Range(1f, 200f)][SerializeField] private float deceleration;

        public float MaxSpeed { get => maxSpeed; set => maxSpeed = value; }
        public float Acceleration { get => acceleration; set => acceleration = value; }
        public float Deceleration { get => deceleration; set => deceleration = value; }

        public MovementStats Stats => new()
        {
            maxSpeed = MaxSpeed,
            acceleration = Acceleration,
            deceleration = Deceleration,
        };
    }

    [Serializable]
    public struct MovementStats : IMovementStats<MovementStats>
    {
        [Range(0f, 20f)] public float maxSpeed;
        [Range(1f, 200f)] public float acceleration;
        [Range(1f, 200f)] public float deceleration;
    }
}
