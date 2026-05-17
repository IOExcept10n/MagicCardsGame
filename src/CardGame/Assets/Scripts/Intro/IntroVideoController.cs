using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

namespace Assets.Scripts.Intro
{
    public sealed class IntroVideoController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private VideoPlayer videoPlayer;

        [Header("Loading")]
        [SerializeField] private SceneReference mainMenuScene;

        private bool _isTransitioning;

        private void Awake()
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }

        private void OnDestroy()
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }

        private void Start()
        {
            videoPlayer.Play();
        }

        private void Update()
        {
            if (_isTransitioning)
                return;

            if (WasSkipPressed())
            {
                SkipIntro();
            }
        }

        private bool WasSkipPressed()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad gamepad = Gamepad.current;

            bool keyboardPressed =
                keyboard != null &&
                (
                    keyboard.escapeKey.wasPressedThisFrame ||
                    keyboard.spaceKey.wasPressedThisFrame ||
                    keyboard.enterKey.wasPressedThisFrame
                );

            bool mousePressed =
                mouse != null &&
                mouse.leftButton.wasPressedThisFrame;

            bool gamepadPressed =
                gamepad != null &&
                gamepad.buttonSouth.wasPressedThisFrame;

            return keyboardPressed || mousePressed || gamepadPressed;
        }

        private void OnVideoFinished(VideoPlayer source)
        {
            LoadMainMenu();
        }

        private void SkipIntro()
        {
            videoPlayer.Stop();

            LoadMainMenu();
        }

        private void LoadMainMenu()
        {
            if (_isTransitioning)
                return;

            _isTransitioning = true;

            StartCoroutine(SceneNavigator.BeginLoadScene(mainMenuScene));
        }
    }
}
