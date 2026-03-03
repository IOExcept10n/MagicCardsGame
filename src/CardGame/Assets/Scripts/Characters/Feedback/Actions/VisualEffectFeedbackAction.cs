using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    /// <summary>
    /// Feedback action for spawning a visual particle effect.
    /// </summary>
    [Serializable]
    public class VisualEffectFeedbackAction : FeedbackAction
    {
        [SerializeField, Tooltip("Prefab of the particle system to spawn.")]
        private GameObject particleSystemPrefab;

        [SerializeField, Tooltip("Whether to attach the particle system to the source GameObject.")]
        private bool attachToSource;

        [SerializeField, Tooltip("Duration of the particle effect in seconds.")]
        private float duration;

        /// <summary>
        /// Prefab to spawn for the visual effect.
        /// </summary>
        public GameObject ParticleSystemPrefab => particleSystemPrefab;

        /// <summary>
        /// Whether the particle system should be parented to the source object.
        /// </summary>
        public bool AttachToSource => attachToSource;

        /// <summary>
        /// Duration of the particle effect in seconds.
        /// </summary>
        public override float Duration => duration;
    }
}
