using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.MainMenu
{
    public class MainMenuView : MonoBehaviour
    {
        public Button ContinueButton;
        public Button PlayButton;
        public Button SettingsButton;
        public Button ExitButton;

        public CanvasGroup MenuGroup;
        public CanvasGroup FadeOverlay;

        public SettingsWindowController SettingsWindow;
    }
}
