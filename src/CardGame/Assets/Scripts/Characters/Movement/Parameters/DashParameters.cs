using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters
{
    [CreateAssetMenu(menuName = "Movement/Dash Movement Settings")]
    public class DashParameters : ParametersBase, IMovementParameters<DashStats>
    {
        [Range(1f, 50f)] [SerializeField] private float speed;
        [Range(0.05f, 1f)] [SerializeField] private float duration;
        [Range(0f, 2f)] [SerializeField] private float cooldown;
        [SerializeField] private bool disableGravity;

        public float Speed => speed;
        public float Duration => duration;
        public float Cooldown => cooldown;
        public bool DisableGravity => disableGravity;

        public DashStats Stats => new()
        {
            cooldown = Cooldown,
            speed = Speed,
            duration = Duration,
            disableGravity = DisableGravity
        };
    }

    [Serializable]
    public struct DashStats : IMovementStats
    {
        [Range(1f, 50f)] public float speed;
        [Range(0.05f, 1f)] public float duration;
        [Range(0f, 2f)] public float cooldown;
        public bool disableGravity;
    }
}
