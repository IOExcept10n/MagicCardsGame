namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    public interface ISkillProcess
    {
        bool IsFinished { get; }
        void Tick(float deltaTime);
        void Interrupt();
    }
}
