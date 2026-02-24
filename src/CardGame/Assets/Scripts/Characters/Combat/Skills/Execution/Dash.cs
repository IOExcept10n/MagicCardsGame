using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class Dash : InstantSkillBase<Dash>
    {
        protected override bool CanExecute(SkillContext context)
        {
            return context.Source.Movement is IDash { CanDash: true } && base.CanExecute(context);
        }

        protected override void Perform(SkillContext context) => (context.Source.Movement as IDash).Dash(context.Direction.GetValueOrDefault());
    }
}
