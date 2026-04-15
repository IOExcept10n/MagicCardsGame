using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD;
using Unity.Cinemachine;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;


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

        private void Awake()
        {
            var player = CharacterFactory.SummonPlayer(playerConfig, new PlayerInputControlSource(inputAdapter), transform.position);
            followingCamera.Target.TrackingTarget = player.transform;
            var cardSystem = player.Get<CardSystem>();
            cardSystem.InitializeDeck(cards);
            cardPanel.Initialize(cardSystem, player);
            hudController.Bind(player);

            player.Combat.DealDamage(player.Lifecycle.Health, new DamageContext
            {
                Amount = 50,
                Source = player.gameObject
            });
        }
    }
}
