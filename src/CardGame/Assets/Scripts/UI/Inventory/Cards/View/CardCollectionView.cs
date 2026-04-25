using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View
{
    public class CardCollectionView : MonoBehaviour
    {
        [SerializeField] private CardGridView grid;

        public CardGridView Grid => grid;
    }
}
