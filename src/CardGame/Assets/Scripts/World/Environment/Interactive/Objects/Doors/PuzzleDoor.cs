using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects.Doors
{
    public class PuzzleDoor : DoorBase
    {
        [SerializeField] private PuzzleConfig puzzle;

        public override string GetPrompt() => isOpened ? null : "Нажмите {0}, чтобы попробовать решить головоломку.";

        public override void Interact(Character player)
        {
            if (isOpened || puzzle == null) return;
            if (PuzzleHost.Instance == null)
            {
                Debug.LogWarning("PuzzleDoor: no PuzzleHost in scene.");
                return;
            }

            var instance = PuzzleHost.Instance.Open(puzzle);
            if (instance == null) return;

            instance.OnSucceeded += OnPuzzleSucceeded;
        }

        private void OnPuzzleSucceeded()
        {
            ApplyOpen(animate: true);
        }
    }
}
