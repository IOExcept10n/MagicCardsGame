using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class Teleport : InstantSkillBase<Teleport>
    {
        protected override bool CanExecute(SkillContext context) => context.WorldPoint is Vector2 point && (context.Source.Movement as ITeleport)?.CanTeleport(point) == true;

        protected override void Perform(SkillContext context) => ((ITeleport)context.Source.Movement).Teleport(context.WorldPoint.GetValueOrDefault());
    }
}