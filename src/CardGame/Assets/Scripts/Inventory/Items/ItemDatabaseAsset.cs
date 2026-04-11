using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items
{
    [CreateAssetMenu(menuName = "GameData/Item Database")]
    public class ItemDatabaseAsset : ScriptableObject
    {
        [SerializeField] private List<ItemDefinition> items;

        public IDefinitionDatabase<ItemDefinition> Create()
            => new DefinitionDatabase<ItemDefinition>(items);
    }
}
