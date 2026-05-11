using MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Defeat;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Overlay;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Pause;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.World;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Parallax;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI
{
    public class PlayerUIBinder : MonoBehaviour, IPlayerUIBinder
    {
        [Header("Bindings")]
        [SerializeField] private CinemachineCamera trackingCamera;
        [SerializeField] private ParallaxSystem parallaxSystem;
        [SerializeField] private HudController hud;
        [SerializeField] private InventoryUI inventory;
        [SerializeField] private CardPanelController cardPanel;
        [SerializeField] private WorldInteractionUI interactionUI;
        [SerializeField] private PauseController pause;
        [SerializeField] private DefeatController defeat;
        [SerializeField] private GameObject rewardPopupPrefab;
        [SerializeField] private InputActionAsset inputAsset;
        [SerializeField] private InventoryButton inventoryButton;

        public void BindPlayer(Character player)
        {
            trackingCamera.Target.TrackingTarget = player.transform;

            var inventoryComponent = player.Get<InventoryComponent>();
            inventory.Initialize(inventoryComponent);

            var cardSystem = player.Get<CardSystem>();
            cardPanel.Initialize(cardSystem, player);
            inventoryButton.Initialize(inventory);

            hud.Bind(player);
            interactionUI.Bind(player.GetComponentInChildren<PlayerInteractor>());
            pause.Initialize(new SettingsService(inputAsset));
            defeat.Bind(player);
            parallaxSystem.Initialize();

            RewardPopup.RegisterPrefab(rewardPopupPrefab);
        }
    }
}
