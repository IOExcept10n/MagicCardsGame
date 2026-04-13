using System;
using System.Collections;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.MainMenu
{
    public class MainMenuActions
    {
        private readonly MainMenuAnimator _animator;
        private readonly MonoBehaviour _coroutineRunner;

        private readonly NewGameAsset _newGameAsset;

        public MainMenuActions(
            MainMenuAnimator animator,
            MonoBehaviour coroutineRunner,
            NewGameAsset newGameAsset)
        {
            _animator = animator;
            _coroutineRunner = coroutineRunner;
            _newGameAsset = newGameAsset;
        }

        public void ContinueGame()
        {
            _coroutineRunner.StartCoroutine(ContinueGameFlow());
        }

        public void StartNewGame()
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
            SaveManager.Instance.StartNewGame(_newGameAsset, "slot_0");
        }

        private IEnumerator ContinueGameFlow()
        {
            yield return _animator.FadeOut();
            SaveManager.Instance.LoadGame("slot_0");
        }
    }
}
