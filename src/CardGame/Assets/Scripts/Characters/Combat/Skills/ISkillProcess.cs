namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Represents a running instance of a skill process.
    /// </summary>
    public interface ISkillProcess
    {
        /// <summary>
        /// Indicates whether the skill process has finished execution.
        /// </summary>
        bool IsFinished { get; }

        /// <summary>
        /// Advances the skill process by the specified time delta.
        /// </summary>
        /// <param name="deltaTime">Time in seconds since the last tick.</param>
        void Tick(float deltaTime);

        /// <summary>
        /// Interrupts the skill process prematurely.
        /// </summary>
        void Interrupt();
    }
}
