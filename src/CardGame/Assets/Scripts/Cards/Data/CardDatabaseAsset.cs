using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    [CreateAssetMenu(menuName = "GameData/Card Database")]
    public class CardDatabaseAsset : ScriptableObject
    {
        [SerializeField] private List<CardDefinition> cards;

        public IDefinitionDatabase<CardDefinition> Create()
            => new DefinitionDatabase<CardDefinition>(cards);
    }
}
