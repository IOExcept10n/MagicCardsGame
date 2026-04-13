using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class PauseService
    {
        public static bool IsPaused { get; private set; }

        public static event Action<bool> OnPauseChanged;

        public static void SetPaused(bool paused)
        {
            if (IsPaused == paused)
                return;

            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;

            OnPauseChanged?.Invoke(paused);
        }

        public static void Toggle() => SetPaused(!IsPaused);
    }
}
