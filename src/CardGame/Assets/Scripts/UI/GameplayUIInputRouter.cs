using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Pause;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI
{
    public class GameplayUIInputRouter : MonoBehaviour
    {
        [SerializeField] private InventoryUI inventory;
        [SerializeField] private PauseInputHandler pause;

        private void Update()
        {
            inventory.CheckInputs();
            pause.CheckInputs();
        }
    }
}
