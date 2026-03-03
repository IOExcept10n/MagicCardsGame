using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    /// <summary>
    /// Feedback action for playing an animation via Animator triggers.
    /// </summary>
    [Serializable]
    public class AnimationFeedbackAction : FeedbackAction
    {
        [SerializeField, Tooltip("Animator trigger name to play the animation.")]
        private string trigger;

        [SerializeField, Tooltip("Duration of the animation in seconds.")]
        private float duration;

        /// <summary>
        /// Name of the Animator trigger to play.
        /// </summary>
        public string Trigger => trigger;

        /// <summary>
        /// Duration of this animation feedback action in seconds.
        /// </summary>
        public override float Duration => duration;
    }
}
