using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class Dash : InstantSkillBase<Dash>
    {
        protected override bool CanExecute(SkillContext context) => context.Source.Movement is IDash { CanDash: true };

        protected override void Perform(SkillContext context) => (context.Source.Movement as IDash).Dash(context.Direction.GetValueOrDefault());
    }
}
