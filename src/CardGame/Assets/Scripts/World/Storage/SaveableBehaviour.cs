using System;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public abstract class SaveableBehaviour : MonoBehaviour, ISaveable
    {
        [SerializeField] protected string id;

        public string ObjectId => id;

        protected virtual void OnEnable()
        {
            SaveableRegistry.Register(this);
        }

        protected virtual void OnDisable()
        {
            SaveableRegistry.Unregister(this);
        }

        public abstract ObjectState CaptureState();

        public abstract void RestoreState(ObjectState state);
    }
}