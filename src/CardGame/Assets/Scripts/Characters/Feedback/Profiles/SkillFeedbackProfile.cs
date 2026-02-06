using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Feedback.Profiles
{
    [Serializable]
    public class SkillFeedbackProfile
    {
        [SerializeField] private SerializableDictionary<SkillDefinition, FeedbackDefinition> actionOverrides;

        public IReadOnlyDictionary<SkillDefinition, FeedbackDefinition> ActionOverrides => actionOverrides;
    }
}
