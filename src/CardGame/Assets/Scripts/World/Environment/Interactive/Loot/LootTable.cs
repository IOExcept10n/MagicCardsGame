using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Loot
{
    [Serializable]
    public class LootTable
    {
        [Serializable]
        public class CardEntry
        {
            public CardDefinition card;
            [Min(1)] public int count = 1;
        }

        [Serializable]
        public class ItemEntry
        {
            public ItemDefinition item;
            [Min(1)] public int count = 1;
        }

        [SerializeField] private List<CardEntry> cards = new();
        [SerializeField] private List<ItemEntry> items = new();

        public IReadOnlyList<CardEntry> Cards => cards;
        public IReadOnlyList<ItemEntry> Items => items;

        public void GrantTo(IInventory inventory)
        {
            if (inventory == null) return;

            foreach (var entry in items)
            {
                if (entry?.item == null) continue;
                inventory.Items.Add(entry.item, entry.count);
            }

            foreach (var entry in cards)
            {
                if (entry?.card == null) continue;
                for (int i = 0; i < entry.count; i++)
                    inventory.Cards.Add(entry.card);
            }
        }

        public IEnumerable<Sprite> Icons
        {
            get
            {
                foreach (var entry in items)
                {
                    if (entry?.item?.Icon == null) continue;
                    for (int i = 0; i < entry.count; i++)
                        yield return entry.item.Icon;
                }
                foreach (var entry in cards)
                {
                    if (entry?.card?.Icon == null) continue;
                    for (int i = 0; i < entry.count; i++)
                        yield return entry.card.Icon;
                }
            }
        }
    }
}
