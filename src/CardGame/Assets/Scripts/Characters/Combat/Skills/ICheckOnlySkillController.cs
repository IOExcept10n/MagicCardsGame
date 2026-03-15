namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Represents a service that can tell if the skill can be executed with specified context on a current skill controller instance.
    /// </summary>
    public interface ICheckOnlySkillController
    {
        /// <summary>
        /// Determines whether the specified skill can be used in the given context.
        /// </summary>
        /// <param name="definition">Skill definition to check.</param>
        /// <param name="context">Execution context for the skill.</param>
        /// <returns>True if the skill can be used; otherwise, false.</returns>
        bool CanUseSkill(SkillDefinition definition, SkillContext context);
    }
}