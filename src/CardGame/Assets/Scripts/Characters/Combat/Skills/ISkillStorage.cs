namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Represents a container that can store and manage a character's skills.
    /// </summary>
    public interface ISkillStorage
    {
        /// <summary>
        /// Gets a skill definition by its id.
        /// </summary>
        /// <param name="skillId">Skill id to get skill for.</param>
        /// <returns>Skill definition instance with specified ID.</returns>
        SkillDefinition GetSkillById(string skillId);

        /// <summary>
        /// Adds a skill to the storage.
        /// </summary>
        /// <param name="definition">The <see cref="SkillDefinition"/> to add.</param>
        void AddSkill(SkillDefinition definition);

        /// <summary>
        /// Removes a skill from the storage.
        /// </summary>
        /// <param name="definition">The <see cref="SkillDefinition"/> to remove.</param>
        /// <returns>True if the skill was successfully removed; otherwise, false.</returns>
        bool RemoveSkill(SkillDefinition definition);
    }
}
