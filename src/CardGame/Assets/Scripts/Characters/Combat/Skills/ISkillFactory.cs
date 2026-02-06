using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Characters.Combat.Skills
{
    public interface ISkillFactory
    {
        bool CanExecute(SkillContext context);
        ISkillProcess Execute(SkillContext context);
    }
}
