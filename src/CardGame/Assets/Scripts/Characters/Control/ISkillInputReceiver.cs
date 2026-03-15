using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control
{
    public interface ISkillInputReceiver
    {
        void RequestSkill(SkillDefinition skill, SkillContext context);
    }
}
