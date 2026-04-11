using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels
{
    public struct ItemVM
    {
        public string ItemId;
        public string Name;
        public Sprite Icon;
        public string Description;
        public int Count;
        public bool IsSelected;
    }
}
