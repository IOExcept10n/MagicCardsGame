using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models
{
    [System.Serializable]
    public class InventoryData
    {
        public List<CardModel> cards;
        public List<ItemModel> items;
        public List<string> deck;
    }

    [System.Serializable]
    public class CardModel
    {
        public string id;
        public string definitionId;
    }

    [System.Serializable]
    public class ItemModel
    {
        public string definitionId;
        public int count;
    }
}
