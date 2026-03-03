namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Base class for instant-execution skills.
    /// <br/>
    /// These skills execute immediately when triggered and finish in the same frame.
    /// </summary>
    /// <typeparam name="TSelf">The concrete skill type deriving from this class.</typeparam>
    public abstract class InstantSkillBase<TSelf> : SkillBase<TSelf>
        where TSelf : SkillBase<TSelf>, new()
    {
        /// <summary>
        /// Executes the skill instantly and immediately interrupts it.
        /// </summary>
        /// <param name="context">Skill execution context.</param>
        public sealed override void Run(SkillContext context)
        {
            Perform(context);
            Interrupt();
        }

        /// <summary>
        /// No-op for instant skills, as they finish immediately.
        /// </summary>
        /// <param name="deltaTime">Time since last tick (ignored).</param>
        public sealed override void Tick(float deltaTime)
        {
        }

        /// <summary>
        /// Performs the actual skill logic.
        /// <br/>
        /// Derived classes must implement this to define the skill's effect.
        /// </summary>
        /// <param name="context">Skill execution context.</param>
        protected abstract void Perform(SkillContext context);
    }
}
