using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    [Serializable]
    public class CombatFeedbackProfile
    {
        [SerializeField] private FeedbackDefinition hitFeedback;
        [SerializeField] private FeedbackDefinition deathFeedback;
        [SerializeField] private FeedbackDefinition healFeedback;
        [SerializeField] private FeedbackDefinition criticalHitFeedback;
        [SerializeField] private FeedbackDefinition damageAbsorbedFeedback;

        public FeedbackDefinition HitFeedback => hitFeedback;

        public FeedbackDefinition DeathFeedback => deathFeedback;

        public FeedbackDefinition HealFeedback => healFeedback;

        public FeedbackDefinition CriticalHitFeedback => criticalHitFeedback;

        public FeedbackDefinition DamageAbsorbedFeedback => damageAbsorbedFeedback;
    }
}
