using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles
{
    [CreateAssetMenu(menuName = "Feedback/Profile")]
    public class FeedbackProfile : ScriptableObject
    {
        [SerializeField] private SkillFeedbackProfile skills = new();
        [SerializeField] private MovementFeedbackProfile movement = new();
        [SerializeField] private CombatFeedbackProfile combat = new();
        [SerializeField] private EffectFeedbackProfile effects = new();

        public EffectFeedbackProfile Effects => effects;

        public SkillFeedbackProfile Skills => skills;

        public MovementFeedbackProfile Movement => movement;

        public CombatFeedbackProfile Combat => combat;
    }
}