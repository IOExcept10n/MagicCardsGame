using System;
using System.Collections.Generic;
using System.Text;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models
{
    [System.Serializable]
    public class SaveData
    {
        public int version;

        public PlayerData player;
        public InventoryData inventory;

        public string currentScene;

        public SerializableDictionary<string, SceneData> scenes;

        public StoryData story;
    }
}
