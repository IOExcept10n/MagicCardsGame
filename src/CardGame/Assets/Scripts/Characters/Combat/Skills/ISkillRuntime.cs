namespace MIDIFrogs.CardGame.Characters.Combat.Skills
{
    internal interface ISkillRuntime
    {
        void InterruptAll();

        void Pause();

        void Resume();
    }
}