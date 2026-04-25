using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models
{
    [System.Serializable]
    public class StoryData
    {
        public List<string> completedEvents;
        public SerializableDictionary<string, int> npcStates;
    }
}
