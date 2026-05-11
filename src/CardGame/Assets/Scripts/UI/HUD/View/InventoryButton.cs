using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    [RequireComponent(typeof(Button))]
    public class InventoryButton : MonoBehaviour
    {
        private Button button;
        private InventoryUI inventoryUI;

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClick);
        }

        private void OnEnable()
        {
            SafeZoneService.OnSafeZoneChanged += OnSafeZoneChanged;
            button.interactable = SafeZoneService.IsInSafeZone;
        }

        private void OnDisable()
        {
            SafeZoneService.OnSafeZoneChanged -= OnSafeZoneChanged;
        }

        public void Initialize(InventoryUI inventoryUI)
        {
            this.inventoryUI = inventoryUI;
        }

        private void OnSafeZoneChanged(Character character, bool inSafeZone)
        {
            button.interactable = inSafeZone;
        }

        private void OnClick()
        {
            inventoryUI?.Open();
        }
    }
}
