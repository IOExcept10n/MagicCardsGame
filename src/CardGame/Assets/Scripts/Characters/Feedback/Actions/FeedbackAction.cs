using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    [Serializable]
    public abstract class FeedbackAction
    {
        [SerializeField] private int priority;
        [SerializeField] private bool interrupt;

        public virtual float Duration => 0f;
        public int Priority => priority;
        public bool Interrupt => interrupt;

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
