using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Scripts.HACK_TO_BE_REMOVED
{
    class HackPLAYERSpawner : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private Character playerPrefab;
        [SerializeField] private SkillsCollection skills;
        [SerializeField] private List<CardDefinition> cards;

        [Header("Bindings")]
        [SerializeField] private CardPanelController cardPanel;
        [SerializeField] private PlayerInputAdapter inputAdapter;
        [SerializeField] private CinemachineCamera followingCamera;


        private void Awake()
        {
            var player = Instantiate(playerPrefab, transform.position, Quaternion.identity);
            player.Initialize(CharacterFactory.CombatContext);
            player.Controller.SetControlSource(new PlayerInputControlSource(inputAdapter));
            followingCamera.Target.TrackingTarget = player.transform;
            cardPanel.Character = player;
            var cardSystem = cardPanel.CardSystem = player.Get<CardSystem>();
            skills.AvailableSkills.ForEach(player.Skills.AddSkill);
            cardSystem.InitializeDeck(cards);
        }
    }
}
