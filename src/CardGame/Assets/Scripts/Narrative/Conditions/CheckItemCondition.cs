using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Conditions
{
    [CreateAssetMenu(menuName = "Dialog System/Conditions/Check Item")]
    public class CheckItemCondition : ConditionAsset
    {
        [SerializeField] private ItemDefinition itemToCheck;
        [SerializeField] private int count = 1;

        public override IDialogCondition Create() => new CheckItem(itemToCheck, count);

        private class CheckItem : IDialogCondition
        {
            private readonly ItemDefinition itemToCheck;
            private readonly int count;

            public CheckItem(ItemDefinition itemToCheck, int count)
            {
                this.itemToCheck = itemToCheck;
                this.count = count;
            }

            public bool Evaluate(IDialogContext context) => DialogContextRouter.Items.TryGet(context, itemToCheck, out var count) && count >= this.count;
        }
    }
}
