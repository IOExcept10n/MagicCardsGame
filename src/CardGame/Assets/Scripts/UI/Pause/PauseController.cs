using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Pause
{
    public class PauseController : MonoBehaviour
    {
        [SerializeField] private PauseView view;
        [SerializeField] private SceneReference mainMenuScene;
        [SerializeField] private SettingsWindowController settings;

        public void Initialize()
        {
            ModalStateService.OnStateChanged += OnModalStateChanged;
            settings.Initialize(new()); // TODO: Don't forget about settings.
        }

        private void OnDestroy()
        {
            ModalStateService.OnStateChanged -= OnModalStateChanged;
        }

        private void OnModalStateChanged(ModalState state)
        {
            if (view != null) view.SetVisible(state == ModalState.PauseMenu);
        }

        public void TogglePause()
        {
            if (ModalStateService.Current == ModalState.None)
            {
                ModalStateService.TryEnter(ModalState.PauseMenu);
                return;
            }

            if (ModalStateService.Current == ModalState.PauseMenu)
            {
                ModalStateService.Exit(ModalState.PauseMenu);
            }
        }

        public void Resume()
        {
            ModalStateService.Exit(ModalState.PauseMenu);
        }

        public void OpenSettings()
        {
            settings.Show();
        }

        public void ExitToMainMenu()
        {
            ModalStateService.Exit(ModalState.PauseMenu);
            SceneNavigator.LoadScene(mainMenuScene);
        }
    }
}
