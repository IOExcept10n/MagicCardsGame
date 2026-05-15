using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Navigation;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.World;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Pause
{
    public class PauseController : MonoBehaviour
    {
        [SerializeField] private PauseView view;
        [SerializeField] private SceneReference mainMenuScene;
        [SerializeField] private SettingsWindowController settings;
        [SerializeField] private MenuFocus pauseFocus;

        public void Initialize()
        {
            ModalStateService.OnStateChanged += OnModalStateChanged;
            settings.Initialize(Game.Services.GetSettings());
            settings.OnClosed += OnSettingsClosed;
        }

        private void OnDestroy()
        {
            ModalStateService.OnStateChanged -= OnModalStateChanged;
            if (settings != null) settings.OnClosed -= OnSettingsClosed;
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

            if (ModalStateService.Current != ModalState.PauseMenu) return;

            if (settings != null && settings.IsOpen)
            {
                settings.Close();
                return;
            }

            ModalStateService.Exit(ModalState.PauseMenu);
        }

        public void Resume()
        {
            if (settings != null && settings.IsOpen) settings.Close();
            ModalStateService.Exit(ModalState.PauseMenu);
        }

        public void OpenSettings()
        {
            settings.Show();
        }

        public void ExitToMainMenu()
        {
            if (settings != null && settings.IsOpen) settings.Close();
            ModalStateService.Exit(ModalState.PauseMenu);
            SceneNavigator.LoadScene(mainMenuScene);
        }

        private void OnSettingsClosed()
        {
            if (pauseFocus != null) pauseFocus.ApplyFocus();
        }
    }
}
