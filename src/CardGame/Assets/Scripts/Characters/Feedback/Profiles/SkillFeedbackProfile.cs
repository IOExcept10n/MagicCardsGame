using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    /// <summary>
    /// Feedback definitions associated with skills.
    /// <br/>
    /// Allows overriding default feedback for specific skills.
    /// </summary>
    [Serializable]
    public class SkillFeedbackProfile
    {
        [SerializeField]
        private SerializableDictionary<SkillDefinition, FeedbackDefinition> actionOverrides;

        /// <summary>
        /// Mapping of skills to their corresponding feedback overrides.
        /// <br/>
        /// <remarks>
        /// Use this dictionary to customize feedback for individual skills instead of using global feedback.
        /// </remarks>
        /// </summary>
        public IReadOnlyDictionary<SkillDefinition, FeedbackDefinition> ActionOverrides => actionOverrides;
    }
}
