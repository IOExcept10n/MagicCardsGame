namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    internal interface ISkillController
    {
        bool CanUseSkill(SkillDefinition definition, SkillContext context);

        ISkillProcess UseSkill(SkillDefinition definition, SkillContext context);
    }
}