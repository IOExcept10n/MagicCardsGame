using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    /// <summary>
    /// Centralized feedback profile for a character.
    /// <br/>
    /// Contains separate sub-profiles for skills, movement, combat, and effects.
    /// </summary>
    [CreateAssetMenu(menuName = "Feedback/Profile")]
    public class FeedbackProfile : ScriptableObject
    {
        [Header("Feedback Sub-Profiles")]

        [SerializeField] private SkillFeedbackProfile skills = new();
        [SerializeField] private MovementFeedbackProfile movement = new();
        [SerializeField] private CombatFeedbackProfile combat = new();
        [SerializeField] private EffectFeedbackProfile effects = new();

        /// <summary>
        /// Feedback related to visual/audio effects applied to the character (status effects, buffs/debuffs, etc.).
        /// </summary>
        public EffectFeedbackProfile Effects => effects;

        /// <summary>
        /// Feedback triggered by skill usage.
        /// </summary>
        public SkillFeedbackProfile Skills => skills;

        /// <summary>
        /// Feedback related to character movement (jumping, dashing, landing, etc.).
        /// </summary>
        public MovementFeedbackProfile Movement => movement;

        /// <summary>
        /// Feedback related to combat events (damage, healing, blocking, etc.).
        /// </summary>
        public CombatFeedbackProfile Combat => combat;
    }
}
