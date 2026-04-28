using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Conditions
{
    [CreateAssetMenu(menuName = "Dialog System/Conditions/Not")]
    public class NotCondition : ConditionAsset
    {
        public ConditionAsset conditionToCheck;

        public override IDialogCondition Create() => new Not(conditionToCheck.Create());

        private class Not : IDialogCondition
        {
            private readonly IDialogCondition trueCondition;

            public Not(IDialogCondition trueCondition)
            {
                this.trueCondition = trueCondition;
            }

            public bool Evaluate(IDialogContext context) => !trueCondition.Evaluate(context);
        }
    }
}
