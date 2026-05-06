using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Narrative;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    public class LastDialog : InteractiveObject
    {
        [SerializeField] private DialogAsset lastDialog;

        [SerializeField] private DialogueAdapter dialogAdapter;

        private bool interacted;

        public override async void Interact(Character player)
        {
            var result = await dialogAdapter.Play(lastDialog, new()
            {
                Player = player,
            });

            if (result.IsSuccessful)
                interacted = true;
        }

        public override ObjectState CaptureState() => new() { isOpened = interacted };

        public override void RestoreState(ObjectState state) => interacted = state.isOpened;

        public override string GetPrompt() => "{0} to talk";
    }
}
