using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class ModalStateService
    {
        public static ModalState Current { get; private set; } = ModalState.None;

        public static bool IsBlocked => Current != ModalState.None;

        public static event Action<ModalState> OnStateChanged;

        public static bool TryEnter(ModalState state)
        {
            if (Current != ModalState.None)
                return false;

            PauseService.SetPaused(true);
            Current = state;
            Time.timeScale = 0f;

            OnStateChanged?.Invoke(Current);

            return true;
        }

        public static void Exit(ModalState state)
        {
            if (Current != state)
                return;

            PauseService.SetPaused(false);
            Current = ModalState.None;
            Time.timeScale = 1f;

            OnStateChanged?.Invoke(Current);
        }
    }

    public enum ModalState
    {
        None,
        DefeatMenu,
        PauseMenu,
        Inventory,
        Dialogue,
        Puzzle,
    }
}
