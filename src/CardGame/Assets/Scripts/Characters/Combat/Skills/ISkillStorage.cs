using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    interface ISkillStorage
    {
        void AddSkill(SkillDefinition definition);
        bool RemoveSkill(SkillDefinition definition);
    }
}
