using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Defeat
{
    public class DefeatController : MonoBehaviour
    {
        [SerializeField] private DefeatView view;
        [SerializeField] private SceneReference mainMenuScene;

        private Character player;

        public void Bind(Character character)
        {
            player = character;

            var lifecycle = character.Get<LifecycleComponent>();
            lifecycle.OnDeath += OnPlayerDeath;
            ModalStateService.OnStateChanged += OnModalStateChanged;
        }

        private void OnDestroy()
        {
            if (player != null)
            {
                var lifecycle = player.Get<LifecycleComponent>();
                lifecycle.OnDeath -= OnPlayerDeath;
            }
            ModalStateService.OnStateChanged -= OnModalStateChanged;
        }

        private void OnModalStateChanged(ModalState state)
        {
            view.SetVisible(state == ModalState.DefeatMenu);
        }

        private void OnPlayerDeath()
        {
            ModalStateService.TryEnter(ModalState.DefeatMenu);
        }

        public void ExitToMainMenu()
        {
            ModalStateService.Exit(ModalState.DefeatMenu);
            SceneNavigator.LoadScene(mainMenuScene);
        }

        public void RestartFromSave()
        {
            ModalStateService.Exit(ModalState.DefeatMenu);

            SaveManager.Instance.ReloadFromCurrentSave();
        }
    }
}
