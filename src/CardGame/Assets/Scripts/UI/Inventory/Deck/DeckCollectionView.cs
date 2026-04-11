using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Deck.View
{
    public class DeckCollectionView : MonoBehaviour
    {
        [SerializeField] private CardGridView grid;

        public CardGridView Grid => grid;
    }
}
