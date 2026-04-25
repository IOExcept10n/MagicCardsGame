using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive
{
    public abstract class InteractiveObject : InteractableBehaviour, ISaveable
    {
        [SerializeField] [HideInInspector] protected string id;

        public string ObjectId => id;

        protected virtual void OnEnable()
        {
            SaveableRegistry.Register(this);
        }

        protected virtual void OnDisable()
        {
            SaveableRegistry.Unregister(this);
        }

        public virtual ObjectState CaptureState() => new();
        public virtual void RestoreState(ObjectState state) { }
    }
}
