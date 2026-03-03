using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Contains all relevant information when executing a skill.
    /// <br/>
    /// Provides references to the source, target, and positional data.
    /// </summary>
    public struct SkillContext
    {
        /// <summary>
        /// The character using the skill.
        /// </summary>
        public Character Source;

        /// <summary>
        /// Optional point in world space targeted by the skill.
        /// </summary>
        public Vector2? WorldPoint;

        /// <summary>
        /// Optional directional vector for skills that use a direction.
        /// </summary>
        public Vector2? Direction;

        /// <summary>
        /// Optional target GameObject (entity) for the skill.
        /// </summary>
        public GameObject Target;

        // TODO: consider adding a reference to the skill user (player/AI/effect)
        // public ISkillUser User;
    }
}
