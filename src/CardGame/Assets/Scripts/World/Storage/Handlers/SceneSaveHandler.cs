using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Handlers
{
    public static class SceneSaveHandler
    {
        public static SceneData SaveScene()
        {
            var data = new SceneData
            {
                objects = new SerializableDictionary<string, ObjectState>()
            };

            foreach (var saveable in SaveableRegistry.GetAll())
            {
                data.objects[saveable.ObjectId] = saveable.CaptureState();
            }

            return data;
        }

        public static void LoadScene(SceneData data)
        {
            foreach (var saveable in SaveableRegistry.GetAll())
            {
                if (data.objects.TryGetValue(saveable.ObjectId, out var state))
                {
                    saveable.RestoreState(state);
                }
            }
        }
    }
}
