using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Actions
{
    [CreateAssetMenu(menuName = "Dialog System/Actions/Add Item")]
    public class AddItemAction : ActionAsset
    {
        [SerializeField] private ItemDefinition itemToAdd;
        [SerializeField] private int count = 1;

        public override IDialogAction Create() => new AddItem(itemToAdd, count);

        private class AddItem : IDialogAction
        {
            private readonly ItemDefinition itemToAdd;
            private readonly int count;

            public AddItem(ItemDefinition itemToAdd, int count)
            {
                this.itemToAdd = itemToAdd;
                this.count = count;
            }

            public void Execute(IDialogContext context)
            {
                if (!DialogContextRouter.Items.TryGet(context, itemToAdd, out int count))
                {
                    count = 0;
                }
                DialogContextRouter.Items.Set(context, itemToAdd, count + this.count);
            }
        }
    }
}
