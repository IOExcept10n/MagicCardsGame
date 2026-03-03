using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    /// <summary>
    /// Feedback action to shake the camera.
    /// </summary>
    [Serializable]
    public class CameraShakeFeedbackAction : FeedbackAction
    {
        public const float LowShakeDuration = 0.5f;
        public const float MediumShakeDuration = 0.75f;
        public const float HighShakeDuration = 1f;

        [SerializeField, Tooltip("Intensity of the camera shake.")]
        private CameraShake shake;

        /// <summary>
        /// Level of camera shake to apply.
        /// </summary>
        public CameraShake Shake => shake;

        /// <summary>
        /// Duration of the camera shake based on intensity.
        /// </summary>
        public override float Duration => Shake switch
        {
            CameraShake.None => 0f,
            CameraShake.Small => LowShakeDuration,
            CameraShake.Medium => MediumShakeDuration,
            CameraShake.Large => HighShakeDuration,
            _ => 0f,
        };
    }
}
