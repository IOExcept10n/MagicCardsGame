namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Represents a single skill slot for a character.
    /// <br/>
    /// Handles cooldowns, availability checks, and executing the skill.
    /// </summary>
    internal class SkillSlot
    {
        private readonly SkillDefinition _definition;
        private readonly ISkillFactory _skillFactory;

        private float _cooldownRemaining;

        /// <summary>
        /// Initializes a new instance of <see cref="SkillSlot"/> for the given skill definition.
        /// </summary>
        /// <param name="definition">The skill definition assigned to this slot.</param>
        public SkillSlot(SkillDefinition definition)
        {
            _definition = definition;
            _skillFactory = definition.SkillExecutor.CreateFactory();
        }

        /// <summary>
        /// Indicates whether the skill is currently off cooldown and available to use.
        /// </summary>
        public bool IsAvailable => _cooldownRemaining <= 0f;

        /// <summary>
        /// Determines whether the skill can be used in the given context.
        /// </summary>
        /// <param name="context">Execution context including source, target, and position.</param>
        /// <returns>True if the skill can be used; otherwise, false.</returns>
        public bool CanUse(SkillContext context)
        {
            return IsAvailable && _skillFactory.CanExecute(context);
        }

        /// <summary>
        /// Executes the skill and returns the associated skill process.
        /// <br/>
        /// Resets the cooldown timer.
        /// </summary>
        /// <param name="context">Execution context for the skill.</param>
        /// <returns>
        /// An <see cref="ISkillProcess"/> representing the running skill, or null if the skill cannot be used.
        /// </returns>
        public ISkillProcess Use(SkillContext context)
        {
            if (!CanUse(context))
                return null;

            _cooldownRemaining = _definition.Cooldown;
            return _skillFactory.Execute(context);
        }

        /// <summary>
        /// Advances the cooldown timer by the specified delta time.
        /// </summary>
        /// <param name="deltaTime">Time in seconds since the last tick.</param>
        public void Tick(float deltaTime)
        {
            if (_cooldownRemaining > 0)
                _cooldownRemaining -= deltaTime;
        }
    }
}
