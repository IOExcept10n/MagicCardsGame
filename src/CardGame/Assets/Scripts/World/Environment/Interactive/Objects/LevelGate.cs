using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    public class LevelGate : InteractiveObject
    {
        [SerializeField] private SceneReference nextLevel;
        [SerializeField] private string targetCheckpointId;

        public override void Interact(Character player) => SaveManager.Instance.TransitionToScene(nextLevel, targetCheckpointId);

        public override string GetPrompt() => "{0} to get to next level...";
    }
}
