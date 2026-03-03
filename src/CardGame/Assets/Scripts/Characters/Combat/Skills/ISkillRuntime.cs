namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Provides runtime control over active skills for a character.
    /// </summary>
    public interface ISkillRuntime
    {
        /// <summary>
        /// Immediately interrupts all currently executing skills.
        /// </summary>
        void InterruptAll();

        /// <summary>
        /// Pauses all active skill processes.
        /// </summary>
        void Pause();

        /// <summary>
        /// Resumes all paused skill processes.
        /// </summary>
        void Resume();
    }
}