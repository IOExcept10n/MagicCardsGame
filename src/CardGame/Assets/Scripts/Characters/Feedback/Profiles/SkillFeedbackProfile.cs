using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    [Serializable]
    public class SkillFeedbackProfile
    {
        [SerializeField] private SerializableDictionary<SkillDefinition, FeedbackDefinition> actionOverrides;

        public IReadOnlyDictionary<SkillDefinition, FeedbackDefinition> ActionOverrides => actionOverrides;
    }
}
