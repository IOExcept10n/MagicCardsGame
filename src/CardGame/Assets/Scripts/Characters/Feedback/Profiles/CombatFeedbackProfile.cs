using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    /// <summary>
    /// Feedback definitions related to combat events.
    /// <br/>
    /// Provides separate feedback for hits, deaths, healing, critical hits, and absorbed damage.
    /// </summary>
    [Serializable]
    public class CombatFeedbackProfile
    {
        [SerializeField] private FeedbackDefinition hitFeedback;
        [SerializeField] private FeedbackDefinition deathFeedback;
        [SerializeField] private FeedbackDefinition healFeedback;
        [SerializeField] private FeedbackDefinition criticalHitFeedback;
        [SerializeField] private FeedbackDefinition damageAbsorbedFeedback;

        /// <summary>Feedback triggered when the character hits another entity.</summary>
        public FeedbackDefinition HitFeedback => hitFeedback;

        /// <summary>Feedback triggered when the character dies.</summary>
        public FeedbackDefinition DeathFeedback => deathFeedback;

        /// <summary>Feedback triggered when the character is healed.</summary>
        public FeedbackDefinition HealFeedback => healFeedback;

        /// <summary>Feedback triggered on a critical hit.</summary>
        public FeedbackDefinition CriticalHitFeedback => criticalHitFeedback;

        /// <summary>Feedback triggered when damage is absorbed by the character.</summary>
        public FeedbackDefinition DamageAbsorbedFeedback => damageAbsorbedFeedback;
    }
}
