using System;
using System.Collections;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.MainMenu
{
    public class MainMenuActions
    {
        private readonly MainMenuAnimator _animator;
        private readonly MonoBehaviour _coroutineRunner;

        private readonly SceneReference _gameScene;

        public MainMenuActions(
            MainMenuAnimator animator,
            MonoBehaviour coroutineRunner,
            SceneReference gameSceneReference)
        {
            _animator = animator;
            _coroutineRunner = coroutineRunner;
            _gameScene = gameSceneReference;
        }

        public void StartGame()
        {
            _coroutineRunner.StartCoroutine(StartGameFlow());
        }

        public void ExitGame()
        {
            Application.Quit();
        }

        public void OpenSettings(Action onOpenSettings)
        {
            onOpenSettings?.Invoke();
        }

        private IEnumerator StartGameFlow()
        {
            yield return _animator.FadeOut();
            yield return SceneNavigator.BeginLoadScene(_gameScene);
        }
    }
}
