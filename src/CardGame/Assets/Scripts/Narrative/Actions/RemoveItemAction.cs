using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Actions
{
    [CreateAssetMenu(menuName = "Dialog System/Actions/Remove Item")]
    public class RemoveItemAction : ActionAsset
    {
        [SerializeField] private ItemDefinition itemToRemove;
        [SerializeField] private int count = 1;

        public override IDialogAction Create() => new RemoveItem(itemToRemove, count);

        private class RemoveItem : IDialogAction
        {
            private readonly ItemDefinition itemToRemove;
            private readonly int count;

            public RemoveItem(ItemDefinition itemToRemove, int count)
            {
                this.itemToRemove = itemToRemove;
                this.count = count;
            }

            public void Execute(IDialogContext context)
            {
                if (DialogContextRouter.Items.TryGet(context, itemToRemove, out int count))
                {
                    DialogContextRouter.Items.Set(context, itemToRemove, count - this.count);
                }
            }
        }
    }
}
