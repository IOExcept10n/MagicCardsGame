using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive
{
    public interface IInteractable
    {
        public Vector3 Position { get; }
        public Vector3 Anchor { get; }
        int Priority { get; }
        public bool CanInteract(Character player);
        public void Interact(Character player);
        public string GetPrompt();
    }
}
