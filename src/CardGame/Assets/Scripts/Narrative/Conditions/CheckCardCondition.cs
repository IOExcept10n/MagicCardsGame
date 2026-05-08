using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Conditions
{
    [CreateAssetMenu(menuName = "Dialog System/Conditions/Check Card")]
    public class CheckCardCondition : ConditionAsset
    {
        [SerializeField] private CardDefinition cardToCheck;
        [SerializeField] private int count = 1;

        public override IDialogCondition Create() => new CheckCard(cardToCheck, count);

        private class CheckCard : IDialogCondition
        {
            private readonly CardDefinition cardToCheck;
            private readonly int count;

            public CheckCard(CardDefinition cardToCheck, int count)
            {
                this.cardToCheck = cardToCheck;
                this.count = count;
            }

            public bool Evaluate(IDialogContext context) => DialogContextRouter.Cards.TryGet(context, cardToCheck, out var cards) && cards.Count >= count;
        }
    }
}
