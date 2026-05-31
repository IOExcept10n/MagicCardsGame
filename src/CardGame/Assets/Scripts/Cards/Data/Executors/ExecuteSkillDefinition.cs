using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    /// <summary>
    /// Defines a type of the card execution that performs a skill execution.
    /// </summary>
    [CreateAssetMenu(menuName = "Cards/Executors/Execute Skill")]
    public class ExecuteSkillDefinition : CardExecutionDefinition
    {
        [SerializeField] private SkillDefinition skill;

        public override bool CanExecute(CardExecutionContext ctx)
            => ctx.SkillChecker.CanUseSkill(skill, new SkillContext
            {
                Source = ctx.Source,
                Target = ctx.Target,
                WorldPoint = ctx.Destination,
                Direction = ctx.Destination - ctx.Source.gameObject.transform.position,
            });

        public override void Execute(CardExecutionContext ctx)
            => ctx.SkillInputReceiver.RequestSkill(skill, new SkillContext
            {
                Source = ctx.Source,
                Target = ctx.Target,
                WorldPoint = ctx.Destination,
                Direction = ctx.Destination - ctx.Source.gameObject.transform.position,
            });
    }
}
