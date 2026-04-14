using System;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared
{
    public class SelectionController
    {
        public event Action<CardInstanceId> OnCardSelected;
        public event Action<ItemInstance> OnItemSelected;

        private CardInstanceId? selectedCard;
        private ItemInstance? selectedItem;

        public void Select(CardInstanceId id)
        {
            selectedCard = id;
            OnCardSelected?.Invoke(id);
        }

        public void Select(ItemInstance item)
        {
            OnItemSelected?.Invoke(item);
        }

        public bool IsSelected(CardInstanceId id)
            => selectedCard.HasValue && selectedCard.Value.Equals(id);

        public bool IsSelected(ItemInstance item)
            => selectedItem.HasValue && selectedItem.Value.Equals(item);

        public void Clear()
        {
            selectedCard = null;
            selectedItem = null;
            OnItemSelected?.Invoke(default);
            OnCardSelected?.Invoke(default);
        }
    }
}
