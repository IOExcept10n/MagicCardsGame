using System.Collections;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Handlers;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage
{
    public static class GameLoader
    {
        public const int CurrentSaveVersion = 1;

        public static IEnumerator LoadGame(SaveData save)
        {
            Game.Services.GetAllServices().ClearCharacterContext();
            yield return SceneNavigator.BeginReloadScene(save.currentScene);

            var context = Object.FindFirstObjectByType<PlayerSceneContext>();
            bool hasSceneData = save.scenes.TryGetValue(save.currentScene, out var sceneSave);
            var player = context.SpawnPlayer(SceneSaveHandler.GetCheckpoint(sceneSave?.playerSpawnerId));

            PlayerSaveHandler.Restore(player, save.player);
            InventorySaveHandler.Restore(player.Get<InventoryComponent>(), save.inventory);
            if (hasSceneData) SceneSaveHandler.LoadScene(sceneSave);
            //StorySaveHandler.Restore(save.story);

            context.CompletePlayerSetup(player);
        }

        public static SaveData BuildSaveData(SaveData prototype)
        {
            var data = new SaveData
            {
                version = CurrentSaveVersion
            };

            var player = Game.Services.GetAllServices().CharacterFactory.CharacterContext.UnitRegistry.WorldCharacterRegistry.FirstOrDefault(x => x.TargetLayers == TargetLayers.Player);

            data.player = PlayerSaveHandler.Capture(player);
            data.inventory = InventorySaveHandler.Capture(player.Get<InventoryComponent>().Inventory);

            data.currentScene = SceneManager.GetActiveScene().name;

            data.scenes = new SerializableDictionary<string, SceneData>();
            foreach (var p in prototype.scenes)
                data.scenes[p.Key] = p.Value;
            data.scenes[data.currentScene] = SceneSaveHandler.SaveScene();

            // data.story = StorySaveHandler.Capture(...)

            return data;
        }
    }
}
