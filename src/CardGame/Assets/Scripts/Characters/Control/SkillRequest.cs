using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control
{
    public struct SkillRequest
    {
        public SkillDefinition Skill;
        public SkillContext Context;

        public SkillRequest(SkillDefinition skill, SkillContext context)
        {
            Skill = skill;
            Context = context;
        }
    }
}
