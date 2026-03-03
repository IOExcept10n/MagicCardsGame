using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    /// <summary>
    /// Base class for a feedback action.
    /// <br/>
    /// Represents a discrete visual/audio/animation effect triggered by character actions or events.
    /// </summary>
    [Serializable]
    public abstract class FeedbackAction
    {
        [Header("Execution Settings")]
        [SerializeField, Tooltip("Priority used to order overlapping feedback actions.")]
        private int priority;

        [SerializeField, Tooltip("Whether this action interrupts other lower-priority feedback actions.")]
        private bool interrupt;

        /// <summary>
        /// Approximate duration of this feedback action in seconds.
        /// <br/>
        /// Override in derived classes to provide actual timing.
        /// </summary>
        public virtual float Duration => 0f;

        /// <summary>Priority of this action relative to other feedback actions.</summary>
        public int Priority => priority;

        /// <summary>Whether this action interrupts lower-priority actions when executed.</summary>
        public bool Interrupt => interrupt;

        /// <summary>
        /// Type of this feedback action.
        /// <br/>
        /// Automatically inferred from derived type.
        /// </summary>
        public virtual FeedbackActionType ActionType => this switch
        {
            VisualEffectFeedbackAction => FeedbackActionType.VisualEffect,
            AnimationFeedbackAction => FeedbackActionType.Animation,
            SoundEffectFeedbackAction => FeedbackActionType.SoundEffect,
            CameraShakeFeedbackAction => FeedbackActionType.CameraShake,
            PostprocessingFeedbackAction => FeedbackActionType.ScreenEffect,
            _ => FeedbackActionType.Unknown,
        };
    }

    /// <summary>
    /// Enumeration of possible feedback action types.
    /// <br/>
    /// Used to categorize actions for execution, filtering, or prioritization.
    /// </summary>
    public enum FeedbackActionType
    {
        Unknown,
        VisualEffect,
        SoundEffect,
        Animation,
        CameraShake,
        ScreenEffect
    }
}
