using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback
{
    [Serializable]
    public class FeedbackDefinition
    {
        [SerializeReference] private FeedbackAction[] actions;

        public IReadOnlyList<FeedbackAction> Actions => actions;

        public bool IsEmpty => actions == null || actions.Length == 0;
    }

    public static class FeedbackDefinitionExtensions
    {
        public static bool IsNullOrEmpty(this FeedbackDefinition feedbackDefinition)
        {
            return feedbackDefinition == null || feedbackDefinition.IsEmpty;
        }
    }
}
