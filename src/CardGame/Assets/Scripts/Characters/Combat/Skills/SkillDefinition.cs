using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Defines a combat skill, including its behavior, cooldown, targeting, and visual feedback.
    /// <br/>
    /// Stored as a <see cref="ScriptableObject"/> for easy data-driven creation in Unity.
    /// </summary>
    [CreateAssetMenu(menuName = "Combat/Skill")]
    public class SkillDefinition : ScriptableObject, IDefinition
    {
        [Header("General Info")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;

        [Header("Balance")]
        [SerializeField] private float cooldown;

        [Header("Behavior")]
        [SerializeField] private SkillTargetType targetType;

        [SerializeReference, SubclassSelector]
        private SkillBase skillExecutor;

        [Header("Feedback")]
        [SerializeField] private FeedbackDefinition defaultFeedback;

        /// <summary>
        /// Unique identifier for the skill.
        /// </summary>
        public string Id => id;

        /// <summary>
        /// Display name of the skill.
        /// </summary>
        public string DisplayName => displayName;

        /// <summary>
        /// Icon representing the skill.
        /// </summary>
        public Sprite Icon => icon;

        /// <summary>
        /// Cooldown duration in seconds before the skill can be used again.
        /// </summary>
        public float Cooldown => cooldown;

        /// <summary>
        /// How the skill targets its effect.
        /// </summary>
        public SkillTargetType TargetType => targetType;

        /// <summary>
        /// Executor that implements the skill's behavior.
        /// </summary>
        public SkillBase SkillExecutor => skillExecutor;

        /// <summary>
        /// Default feedback to display when the skill is used.
        /// </summary>
        public FeedbackDefinition DefaultFeedback => defaultFeedback;
    }

    /// <summary>
    /// Enum defining possible target types for a skill.
    /// </summary>
    [Serializable]
    public enum SkillTargetType
    {
        /// <summary>
        /// Skill targets self.
        /// </summary>
        Self,

        /// <summary>
        /// Skill targets a direction vector.
        /// </summary>
        Direction,

        /// <summary>
        /// Skill targets a point in space.
        /// </summary>
        Point,

        /// <summary>
        /// Skill targets another entity or character.
        /// </summary>
        Target
    }
}
