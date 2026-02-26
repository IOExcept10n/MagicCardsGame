using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class DeckView : MonoBehaviour
    {
        [SerializeField] private TMP_Text indicator;

        public void UpdateCount(int count) => indicator.text = count.ToString();
    }
}
