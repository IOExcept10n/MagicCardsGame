using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    public class Firepit : InteractiveObject
    {
        public override void Interact(Character player)
        {
            SaveManager.Instance.SaveGame("slot_0");
            Debug.Log("Game saved successfully!");
        }

        public override string GetPrompt() => "Press {0} to save game.";
    }
}
