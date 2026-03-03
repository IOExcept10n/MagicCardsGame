using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback
{
    /// <summary>
    /// Represents a collection of feedback actions associated with a character or skill.
    /// <br/>
    /// Feedback actions can include visual, audio, or gameplay effects that occur in response to events.
    /// </summary>
    [Serializable]
    public class FeedbackDefinition
    {
        /// <summary>
        /// Array of feedback actions that are executed sequentially.
        /// </summary>
        [SerializeReference]
        private FeedbackAction[] actions;

        /// <summary>
        /// Read-only access to the feedback actions.
        /// </summary>
        public IReadOnlyList<FeedbackAction> Actions => actions;

        /// <summary>
        /// Indicates whether this feedback definition contains no actions.
        /// </summary>
        public bool IsEmpty => actions == null || actions.Length == 0;
    }

    /// <summary>
    /// Extension methods for <see cref="FeedbackDefinition"/>.
    /// </summary>
    public static class FeedbackDefinitionExtensions
    {
        /// <summary>
        /// Determines whether a <see cref="FeedbackDefinition"/> is null or contains no actions.
        /// </summary>
        /// <param name="feedbackDefinition">The feedback definition to check.</param>
        /// <returns>True if null or empty; otherwise, false.</returns>
        public static bool IsNullOrEmpty(this FeedbackDefinition feedbackDefinition)
        {
            return feedbackDefinition == null || feedbackDefinition.IsEmpty;
        }
    }
}
