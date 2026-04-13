using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive
{
    public abstract class InteractableBehaviour : MonoBehaviour, IInteractable
    {
        public Vector3 Position => transform.position;
        public virtual Vector3 Anchor => Position;

        public virtual int Priority { get; }

        public virtual bool CanInteract(Character player) => true;

        public abstract void Interact(Character player);

        public virtual string GetPrompt() => "Press {0} to interact.";
    }
}
