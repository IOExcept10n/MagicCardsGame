using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    /// <summary>
    /// Defines a type of the card execution that allows stacking multiple execution effects.
    /// </summary>
    [CreateAssetMenu(menuName = "Cards/Executors/Composite")]
    public class CompositeExecutionDefinition : CardExecutionDefinition
    {
        [SerializeField] private CardExecutionDefinition[] executions;

        public override void Execute(CardExecutionContext ctx)
        {
            foreach (var exec in executions)
                exec.Execute(ctx);
        }
    }
}
