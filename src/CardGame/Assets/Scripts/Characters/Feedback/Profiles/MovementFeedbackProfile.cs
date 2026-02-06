using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Feedback.Profiles
{
    [Serializable]
    public class MovementFeedbackProfile
    {
        [SerializeField] private FeedbackDefinition jumpFeedback;
        [SerializeField] private FeedbackDefinition landFeedback;
        [SerializeField] private FeedbackDefinition dashFeedback;
        [SerializeField] private FeedbackDefinition teleportStartFeedback;
        [SerializeField] private FeedbackDefinition teleportEndFeedback;

        public FeedbackDefinition JumpFeedback => jumpFeedback;

        public FeedbackDefinition LandFeedback => landFeedback;

        public FeedbackDefinition DashFeedback => dashFeedback;

        public FeedbackDefinition TeleportStartFeedback => teleportStartFeedback;

        public FeedbackDefinition TeleportEndFeedback => teleportEndFeedback;
    }
}
