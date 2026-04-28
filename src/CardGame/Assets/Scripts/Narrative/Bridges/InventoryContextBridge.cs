using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Narrative.ContextAccessors;
using MIDIFrogs.DialogSystem.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Bridges
{
    public class InventoryContextBridge : IDialogContextBridge
    {
        public void Extract(IDialogContext dialogContext, NarrativeContext narrativeContext)
        {
            var inventory = narrativeContext.Player.Get<InventoryComponent>();
            if (inventory == null)
                return;

            inventory.Inventory.Items.Reset(ItemContextAccessor.GetItems(dialogContext));
            inventory.Inventory.Cards.Reset(CardContextAccessor.GetCards(dialogContext));
        }

        public void Inject(IDialogContext dialogContext, NarrativeContext narrativeContext)
        {
            var inventory = narrativeContext.Player.Get<InventoryComponent>();
            if (inventory == null)
                return;
            foreach (var cardGroup in inventory.Inventory.Cards.Cards.GroupBy(x => x.DefinitionId))
            {
                DialogContextRouter.Cards.SetById(dialogContext, cardGroup.Key, cardGroup.Select(x => x.InstanceId).ToList());
            }

            foreach (var item in inventory.Inventory.Items.Items)
            {
                DialogContextRouter.Items.SetById(dialogContext, item.ItemId, item.Count);
            }
        }
    }
}
