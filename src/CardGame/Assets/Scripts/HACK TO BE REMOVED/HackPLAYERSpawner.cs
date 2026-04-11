using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Scripts.HACK_TO_BE_REMOVED
{
    class HackPLAYERSpawner : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private SummonConfiguration playerConfig;
        [SerializeField] private List<CardDefinition> cards;

        [Header("Bindings")]
        [SerializeField] private CardPanelController cardPanel;
        [SerializeField] private PlayerInputAdapter inputAdapter;
        [SerializeField] private CinemachineCamera followingCamera;
        [SerializeField] private HudController hudController;
        [SerializeField] private InventoryUI inventory;

        private void Awake()
        {
            var player = CharacterFactory.SummonPlayer(playerConfig, new PlayerInputControlSource(inputAdapter), transform.position);
            followingCamera.Target.TrackingTarget = player.transform;

            var inventoryComponent = player.Get<InventoryComponent>();
            List<CardInstanceId> ids = new();
            foreach (var card in cards)
            {
                var c = inventoryComponent.Inventory.Cards.Add(card);
                ids.Add(c.InstanceId);
            }

            var cardSystem = player.Get<CardSystem>();
            var definitionDatabase = player.CharacterContext.GameDatabase.GetDatabase<CardDefinition>();
            player.Events.Subscribe<DeckRebuiltEvent>(e => cardSystem.InitializeDeck(inventoryComponent.Inventory.ActiveDeck.Select(x => definitionDatabase.Get(inventoryComponent.Inventory.Cards[x].DefinitionId))));
            inventoryComponent.TrySetDeck(ids);
            inventory.Initialize(inventoryComponent);
            cardPanel.Initialize(cardSystem, player);

            player.Get<ManaSystem>().AddMax(10);
            hudController.Bind(player);
        }
    }
}
