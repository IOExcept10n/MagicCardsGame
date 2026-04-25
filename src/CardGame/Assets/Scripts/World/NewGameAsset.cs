using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    [CreateAssetMenu(menuName = "New Game Configuration")]
    public class NewGameAsset : ScriptableObject
    {
        [SerializeField] private CardDefinition[] initialDeck;
        [SerializeField] private SceneReference initialScene;
        [SerializeField] private SerializableDictionary<ItemDefinition, int> initialInventory;

        public IEnumerable<CardDefinition> InitialDeck => initialDeck.EmptyIfNull();

        public IEnumerable<ItemInstance> InitialInventory => initialInventory.EmptyIfNull().Select(x => new ItemInstance(x.Key.Id, x.Value));

        public string InitialSceneName => initialScene.sceneName;
    }
}
