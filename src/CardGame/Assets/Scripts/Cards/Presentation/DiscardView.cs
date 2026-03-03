using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Visual representation of the discard pile.
    /// <br/>
    /// Provides a drop zone for drag-and-drop and updates the card count indicator.
    /// </summary>
    public class DiscardView : MonoBehaviour
    {
        [SerializeField] private RectTransform dropZone;
        [SerializeField] private TMP_Text indicator;

        /// <summary>
        /// Drop zone for drag-and-drop targeting.
        /// </summary>
        public RectTransform DropZone => dropZone;

        /// <summary>
        /// Updates the discard pile count display.
        /// </summary>
        /// <param name="count">Current number of cards in the discard pile.</param>
        public void UpdateCount(int count) => indicator.text = count.ToString();
    }
}
