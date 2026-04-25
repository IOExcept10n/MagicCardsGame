using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    internal class JsonFileSaveStorage : ISaveStorage
    {
        private string GetPath(string slot)
        {
            return Path.Combine(Application.persistentDataPath, $"saves/{slot}.json");
        }

        public void Save(string slot, SaveData data)
        {
            var path = GetPath(slot);
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            var json = JsonUtility.ToJson(data, true);
            File.WriteAllText(path, json);
        }

        public SaveData Load(string slot)
        {
            var path = GetPath(slot);

            if (!File.Exists(path))
                return null;

            var json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }

        public bool Exists(string slot)
        {
            return File.Exists(GetPath(slot));
        }
    }
}
