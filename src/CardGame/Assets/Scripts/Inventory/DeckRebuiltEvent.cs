using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory
{
    public readonly struct DeckRebuiltEvent : IGameplayEvent
    {
        public DeckRebuiltEvent(GameObject source)
        {
            Source = source;
        }

        public GameObject Source { get; }

        public GameplayEventType Type => GameplayEventType.DeckRebuilt;
    }
}
