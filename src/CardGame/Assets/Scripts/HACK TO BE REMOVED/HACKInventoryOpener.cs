using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.HACK_TO_BE_REMOVED
{
    internal class HACKInventoryOpener : MonoBehaviour
    {
        private IInventoryUIService ui;

        private void Start()
        {
            CharacterContext ctx = (CharacterContext)typeof(CharacterFactory).GetField("characterContext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
            var inventory = ctx.UnitRegistry.WorldCharacterRegistry.Select(x => x.Get<InventoryComponent>()).FirstOrDefault(x => x != null);
            ui = inventory.UIService;
        }

        private void Update()
        {
            if (Keyboard.current.iKey.wasPressedThisFrame)
            {
                if (!ui.IsOpen)
                    ui.Open();
                else
                    ui.Close();
            }
        }
    }
}
