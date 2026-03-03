using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    /// <summary>
    /// Feedback action to play an audio clip.
    /// </summary>
    [Serializable]
    public class SoundEffectFeedbackAction : FeedbackAction
    {
        [SerializeField, Tooltip("Audio clip to play.")]
        private AudioClip clip;

        /// <summary>
        /// Clip to play for this sound effect.
        /// </summary>
        public AudioClip Clip => clip;

        /// <summary>
        /// Duration of the sound effect in seconds.
        /// </summary>
        public override float Duration => clip.length;
    }
}
