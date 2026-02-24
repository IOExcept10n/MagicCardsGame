using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    [CreateAssetMenu(menuName = "Movement/Movement Speed Settings")]
    public class MovementParameters : ParametersBase, IMovementParameters<MovementStats>
    {
        [Range(0f, 20f)][SerializeField] private float maxSpeed;
        [Range(1f, 200f)][SerializeField] private float acceleration;
        [Range(1f, 200f)][SerializeField] private float deceleration;

        public float MaxSpeed => maxSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;

        public MovementStats Stats => new()
        {
            maxSpeed = MaxSpeed,
            acceleration = Acceleration,
            deceleration = Deceleration,
        };
    }

    [Serializable]
    public struct MovementStats : IMovementStats
    {
        [Range(0f, 20f)] public float maxSpeed;
        [Range(1f, 200f)] public float acceleration;
        [Range(1f, 200f)] public float deceleration;
    }
}
