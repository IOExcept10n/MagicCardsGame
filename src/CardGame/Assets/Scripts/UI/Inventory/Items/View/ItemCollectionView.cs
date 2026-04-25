using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items.View
{
    public class ItemCollectionView : MonoBehaviour
    {
        [SerializeField] private ItemGridView grid;

        public ItemGridView Grid => grid;
    }
}
