using System;
using MIDIFrogs.CardGame.Characters.Feedback;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Combat.Skills
{
    [CreateAssetMenu(menuName = "Combat/Skill")]
    public class SkillDefinition : ScriptableObject
    {
        [Header("General Info")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;

        [Header("Balance")]
        [SerializeField] private float cooldown;
        [SerializeField] private float cost;

        [Header("Behavior")]
        [SerializeField] private SkillTargetType targetType;

        [SerializeReference, SubclassSelector]
        private SkillBase skillExecutor;

        [Header("Feedback")]
        [SerializeField] private FeedbackDefinition defaultFeedback;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public float Cooldown => cooldown;
        public float Cost => cost;
        public SkillTargetType TargetType => targetType;
        public SkillBase SkillExecutor => skillExecutor;
        public FeedbackDefinition DefaultFeedback => defaultFeedback;
    }

    [Serializable]
    public enum SkillTargetType
    {
        Self,
        Direction,
        Point,
        Target
    }
}
