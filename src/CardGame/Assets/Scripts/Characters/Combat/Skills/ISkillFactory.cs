namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Factory interface for executing skills based on a given context.
    /// </summary>
    public interface ISkillFactory
    {
        /// <summary>
        /// Checks whether a skill can be executed given the specified context.
        /// </summary>
        /// <param name="context">Context containing source, target, and positional data.</param>
        /// <returns>True if execution is possible; otherwise, false.</returns>
        bool CanExecute(SkillContext context);

        /// <summary>
        /// Executes the skill and returns a running skill process.
        /// </summary>
        /// <param name="context">Context for skill execution.</param>
        /// <returns>A skill process that can be ticked or interrupted.</returns>
        ISkillProcess Execute(SkillContext context);
    }
}
