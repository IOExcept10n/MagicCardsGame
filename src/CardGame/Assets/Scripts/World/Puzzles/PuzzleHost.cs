using System;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles
{
    public class PuzzleHost : MonoBehaviour
    {
        [SerializeField] private Transform canvasParent;

        public static PuzzleHost Instance { get; private set; }

        private IPuzzle activePuzzle;
        private Action<ModalState> modalChangedHandler;

        private void Awake()
        {
            Instance = this;
            if (canvasParent == null) canvasParent = transform;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public IPuzzle Open(PuzzleConfig config)
        {
            if (config == null || activePuzzle != null) return null;
            if (!ModalStateService.TryEnter(ModalState.Puzzle)) return null;

            var puzzle = config.CreateInstance(canvasParent);
            if (puzzle == null)
            {
                ModalStateService.Exit(ModalState.Puzzle);
                return null;
            }

            activePuzzle = puzzle;

            puzzle.OnSucceeded += HandleSucceeded;
            puzzle.OnFailed += HandleFailed;

            modalChangedHandler = state =>
            {
                if (state != ModalState.Puzzle && activePuzzle != null)
                    activePuzzle.Cancel();
            };
            ModalStateService.OnStateChanged += modalChangedHandler;

            puzzle.Begin();
            return puzzle;
        }

        private void HandleSucceeded()
        {
            ReleaseModal();
        }

        private void HandleFailed()
        {
            ReleaseModal();
        }

        private void ReleaseModal()
        {
            activePuzzle = null;
            if (modalChangedHandler != null)
            {
                ModalStateService.OnStateChanged -= modalChangedHandler;
                modalChangedHandler = null;
            }
            if (ModalStateService.Current == ModalState.Puzzle)
                ModalStateService.Exit(ModalState.Puzzle);
        }
    }
}
