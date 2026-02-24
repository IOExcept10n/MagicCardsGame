namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    internal class SkillSlot
    {
        private readonly SkillDefinition _definition;
        private readonly ISkillFactory _skillFactory;

        private float _cooldownRemaining;

        public SkillSlot(SkillDefinition definition)
        {
            _definition = definition;
            _skillFactory = definition.SkillExecutor.CreateFactory();
        }

        public bool IsAvailable => _cooldownRemaining <= 0f;

        public bool CanUse(SkillContext context)
        {
            return IsAvailable && _skillFactory.CanExecute(context);
        }

        public ISkillProcess Use(SkillContext context)
        {
            if (!CanUse(context))
                return null;

            _cooldownRemaining = _definition.Cooldown;
            return _skillFactory.Execute(context);
        }

        public void Tick(float deltaTime)
        {
            if (_cooldownRemaining > 0)
                _cooldownRemaining -= deltaTime;
        }
    }
}
