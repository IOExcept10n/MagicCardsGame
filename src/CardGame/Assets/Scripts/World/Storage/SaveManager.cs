using System;
using System.Collections;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public class SaveManager : MonoBehaviour, ISaveManager
    {
        private readonly ISaveStorage storage = new JsonFileSaveStorage();

        private SaveData currentSave;
        private string currentSlot;

        public static SaveManager Instance { get; private set; }

        public void LoadGame(string slot) => StartCoroutine(LoadGameAsync(slot));

        public IEnumerator LoadGameAsync(string slot)
        {
            if (!storage.Exists(slot))
                yield break;

            currentSave = storage.Load(slot);
            currentSlot = slot;
            /*
             * if (save.version < CURRENT_VERSION)
                {
                    save = SaveUpgrader.Upgrade(save);
                }
             *
             */

            yield return GameLoader.LoadGame(currentSave);
        }

        public void ReloadFromCurrentSave() => StartCoroutine(GameLoader.LoadGame(currentSave));

        public bool SaveExists(string slot) => storage.Exists(slot);

        public void SaveGame(string checkpointId = null)
        {
            currentSave = GameLoader.BuildSaveData(currentSave);
            if (currentSave.scenes.TryGetValue(currentSave.currentScene, out var scene))
                scene.playerSpawnerId = checkpointId;
            storage.Save(currentSlot, currentSave);
        }

        public void StartNewGame(NewGameAsset newGameConfig, string slot) => StartCoroutine(StartNewGameAsync(newGameConfig, slot));

        public IEnumerator StartNewGameAsync(NewGameAsset newGameConfig, string slot)
        {
            currentSave = BuildNewGameSave(newGameConfig);
            currentSlot = slot;
            storage.Save(slot, currentSave);
            yield return GameLoader.LoadGame(currentSave);
        }

        public void TransitionToScene(SceneReference scene, string targetCheckpointId = null) => StartCoroutine(TransitionToSceneAsync(scene, targetCheckpointId));

        public IEnumerator TransitionToSceneAsync(SceneReference scene, string targetCheckpointId = null)
        {
            currentSave = GameLoader.BuildSaveData(currentSave);
            currentSave.currentScene = scene.sceneName;
            if (!currentSave.scenes.TryGetValue(currentSave.currentScene, out var sceneSnapshot))
            {
                sceneSnapshot = currentSave.scenes[currentSave.currentScene] = new();
            }
            sceneSnapshot.playerSpawnerId = targetCheckpointId;
            storage.Save(currentSlot, currentSave);
            yield return GameLoader.LoadGame(currentSave);
        }

        private void Awake()
        {
            Instance = this;
        }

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
