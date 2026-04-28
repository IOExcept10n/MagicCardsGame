using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.DialogSystem.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.ContextAccessors
{
    public class ItemContextAccessor : DialogContextAccessor<ItemDefinition, int>
    {
        private const string Prefix = "Inventory.Item.";
        private const int PrefixLength = 15;

        public override string GetLabel(ItemDefinition key) => $"{Prefix}{key.Id}";

        public static string GetItemId(string label) => label[PrefixLength..];

        public void SetById(IDialogContext context, string id, int count) => context.SetValue(Prefix + id, count);

        public static IEnumerable<ItemInstance> GetItems(IDialogContext dialogContext)
            => dialogContext.Records
                .Where(x => x.Key.StartsWith(Prefix))
                .Select(x => new ItemInstance(GetItemId(x.Key), (int)x.Value));
    }
}
