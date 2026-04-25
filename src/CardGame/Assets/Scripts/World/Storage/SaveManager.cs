using System;
using System.Collections;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public class SaveManager : MonoBehaviour, ISaveManager
    {
        private readonly ISaveStorage storage = new JsonFileSaveStorage();

        public static SaveManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void StartNewGame(NewGameAsset newGameConfig, string slot) => StartCoroutine(StartNewGameAsync(newGameConfig, slot));

        public void LoadGame(string slot) => StartCoroutine(LoadGameAsync(slot));

        public IEnumerator StartNewGameAsync(NewGameAsset newGameConfig, string slot)
        {
            var save = BuildNewGameSave(newGameConfig);
            storage.Save(slot, save);
            yield return GameLoader.LoadGame(save);
        }

        public IEnumerator LoadGameAsync(string slot)
        {
            if (!storage.Exists(slot))
                yield break;

            var save = storage.Load(slot);
            /*
             * if (save.version < CURRENT_VERSION)
                {
                    save = SaveUpgrader.Upgrade(save);
                }
             * 
             */

            yield return GameLoader.LoadGame(save);
        }

        public void SaveGame(string slot)
        {
            var oldSave = storage.Load(slot);
            var newSave = GameLoader.BuildSaveData(oldSave);
            storage.Save(slot, newSave);
        }

        public bool SaveExists(string slot) => storage.Exists(slot);

        private SaveData BuildNewGameSave(NewGameAsset newGameConfig)
        {
            var cardInventory = newGameConfig.InitialDeck
                .Select(c => new CardModel
                {
                    definitionId = c.Id,
                    id = Guid.NewGuid().ToString(),
                }).ToList();

            return new SaveData
            {
                currentScene = newGameConfig.InitialSceneName,
                inventory = new InventoryData
                {
                    cards = cardInventory,
                    deck = cardInventory.Select(x => x.id).ToList(),
                    items = newGameConfig.InitialInventory.Select(x => new ItemModel
                    {
                        count = x.Count,
                        definitionId = x.ItemId,
                    }).ToList(),
                },
                player = new(),
                scenes = new(),
                story = new(),
                version = GameLoader.CurrentSaveVersion,
            };
        }
    }
}
