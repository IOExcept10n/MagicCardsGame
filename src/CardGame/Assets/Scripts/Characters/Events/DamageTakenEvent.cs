using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Events
{
    public readonly struct DamageTakenEvent : IGameplayEvent
    {
        public GameObject Source { get; }
        public GameObject Attacker { get; }
        public int Amount { get; }
        public bool IsCritical { get; }

        public GameplayEventType Type => GameplayEventType.DamageTaken;

        public DamageTakenEvent(GameObject source, GameObject attacker, int amount, bool isCritical = false)
        {
            Source = source;
            Attacker = attacker;
            Amount = amount;
            IsCritical = isCritical;
        }
    }
}
