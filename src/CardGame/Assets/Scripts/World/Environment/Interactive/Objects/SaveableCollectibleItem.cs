using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    public class SaveableCollectibleItem : CollectibleItem, ISaveable
    {
        [SerializeField][HideInInspector] private string id;
        [SerializeField] private bool startsReleased = true;

        private bool released;

        public string ObjectId => id;

        private void Awake()
        {
            released = startsReleased;
        }

        private void OnEnable()
        {
            SaveableRegistry.Register(this);
            ApplyVisibility();
        }

        private void OnDisable()
        {
            SaveableRegistry.Unregister(this);
        }

        public void Release()
        {
            if (released) return;
            released = true;
            ApplyVisibility();
        }

        public ObjectState CaptureState() => new()
        {
            isOpened = collected,
            isReleased = released,
            isActive = gameObject.activeSelf,
        };

        public void RestoreState(ObjectState state)
        {
            if (state == null) return;

            collected = state.isOpened;
            released = state.isReleased || startsReleased;

            ApplyVisibility();
        }

        private void ApplyVisibility()
        {
            bool visible = released && !collected;
            if (visuals != null) visuals.SetActive(visible);
            if (pickupCollider != null) pickupCollider.enabled = visible;
        }
    }
}
