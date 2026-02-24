namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    public abstract class InstantSkillBase<TSelf> : SkillBase<TSelf> where TSelf : SkillBase<TSelf>, new()
    {
        public sealed override void Run(SkillContext context)
        {
            Perform(context);
            Interrupt();
        }

        public sealed override void Tick(float deltaTime)
        {
        }

        protected abstract void Perform(SkillContext context);
    }
}