namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Controller interface for validating and using skills.
    /// </summary>
    public interface ISkillController : ICheckOnlySkillController
    {

        /// <summary>
        /// Uses the skill and returns a skill process for management.
        /// </summary>
        /// <param name="definition">Skill definition to use.</param>
        /// <param name="context">Execution context for the skill.</param>
        /// <returns>An <see cref="ISkillProcess"/> instance representing the running skill.</returns>
        ISkillProcess UseSkill(SkillDefinition definition, SkillContext context);
    }
}
