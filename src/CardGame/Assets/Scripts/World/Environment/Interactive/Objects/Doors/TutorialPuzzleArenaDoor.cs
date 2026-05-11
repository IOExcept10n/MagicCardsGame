using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects.Doors
{
    public class TutorialPuzzleArenaDoor : DoorBase
    {
        [SerializeField] private PuzzleConfig puzzle;
        [SerializeField] private EnemyArea area;

        private bool arenaMode;

        public override bool CanInteract(Character player) => !isOpened;

        public override string GetPrompt()
        {
            if (isOpened) return null;
            if (!arenaMode) return "Нажмите {0}, чтобы попробовать решить головоломку.";
            return area != null && !area.IsClear ? "В области ещё есть враги." : "Нажмите {0}, чтобы открыть.";
        }

        public override void Interact(Character player)
        {
            if (isOpened) return;

            if (!arenaMode)
            {
                if (puzzle == null) return;
                if (PuzzleHost.Instance == null)
                {
                    Debug.LogWarning("TutorialPuzzleArenaDoor: no PuzzleHost in scene.");
                    return;
                }

                var instance = PuzzleHost.Instance.Open(puzzle);
                if (instance == null) return;

                instance.OnSucceeded += OnPuzzleSucceeded;
                return;
            }

            if (area != null && !area.IsClear) return;
            ApplyOpen(animate: true);
        }

        public override void Close(bool animate = true)
        {
            if (!isOpened) return;
            base.Close(animate);
            arenaMode = true;
        }

        public override ObjectState CaptureState()
        {
            var state = base.CaptureState();
            state.customState = arenaMode ? 1 : 0;
            return state;
        }

        public override void RestoreState(ObjectState state)
        {
            base.RestoreState(state);
            if (state == null) return;
            arenaMode = state.customState == 1;
        }

        private void OnPuzzleSucceeded()
        {
            ApplyOpen(animate: true);
        }
    }
}
