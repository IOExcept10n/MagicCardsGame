using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    public abstract class CharacterComponent : MonoBehaviour
    {
        [SerializeField] private Character character;

        protected Character Character => character;

        protected virtual void Awake()
        {
            if (character == null && !TryGetComponent(out character))
                Debug.LogWarning("Component couldn't find Character main component. Ensure it is directly registered or they're on the same GameObject.");
        }

        protected void BroadcastEvent<T>(T eventInfo) where T : IGameplayEvent => Character.Events.Publish(eventInfo);
    }
}