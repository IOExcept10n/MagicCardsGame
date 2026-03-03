using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    /// <summary>
    /// Feedback definitions related to movement actions.
    /// <br/>
    /// Includes jumping, landing, dashing, and teleporting.
    /// </summary>
    [Serializable]
    public class MovementFeedbackProfile
    {
        [SerializeField] private FeedbackDefinition jumpFeedback;
        [SerializeField] private FeedbackDefinition landFeedback;
        [SerializeField] private FeedbackDefinition dashFeedback;
        [SerializeField] private FeedbackDefinition teleportStartFeedback;
        [SerializeField] private FeedbackDefinition teleportEndFeedback;

        /// <summary>Feedback triggered when the character jumps.</summary>
        public FeedbackDefinition JumpFeedback => jumpFeedback;

        /// <summary>Feedback triggered when the character lands.</summary>
        public FeedbackDefinition LandFeedback => landFeedback;

        /// <summary>Feedback triggered when the character performs a dash.</summary>
        public FeedbackDefinition DashFeedback => dashFeedback;

        /// <summary>Feedback triggered when teleportation begins.</summary>
        public FeedbackDefinition TeleportStartFeedback => teleportStartFeedback;

        /// <summary>Feedback triggered when teleportation ends.</summary>
        public FeedbackDefinition TeleportEndFeedback => teleportEndFeedback;
    }
}
