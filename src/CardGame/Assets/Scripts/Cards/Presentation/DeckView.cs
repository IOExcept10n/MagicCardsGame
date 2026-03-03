using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Visual representation of a deck.
    /// <br/>
    /// Updates the card count indicator for the deck.
    /// </summary>
    public class DeckView : MonoBehaviour
    {
        [SerializeField] private TMP_Text indicator;

        /// <summary>
        /// Updates the deck count display.
        /// </summary>
        /// <param name="count">Current number of cards in the deck.</param>
        public void UpdateCount(int count) => indicator.text = count.ToString();
    }

}
