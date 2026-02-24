namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    internal interface ISkillRuntime
    {
        void InterruptAll();

        void Pause();

        void Resume();
    }
}