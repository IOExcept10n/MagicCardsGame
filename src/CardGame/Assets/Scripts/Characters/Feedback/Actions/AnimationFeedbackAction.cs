using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    [Serializable]
    public class AnimationFeedbackAction : FeedbackAction
    {
        [SerializeField] private string trigger;
        [SerializeField] private float duration;

        public string Trigger => trigger;
        public override float Duration => duration;
    }
}
