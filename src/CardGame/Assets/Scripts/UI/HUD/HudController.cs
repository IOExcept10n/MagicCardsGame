using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD
{
    public class HudController : MonoBehaviour
    {
        [SerializeField] private HealthView healthView;
        [SerializeField] private ManaView manaView;
        [SerializeField] private EffectsView effectsView;
        [SerializeField] private AvatarView avatarView;
        [SerializeField] private BossHealthView bossView;

        private CharacterState state;

        public void Bind(Character character)
        {
            state = new(character);

            healthView.Bind(state.Health);
            manaView.Bind(state.Mana);
            effectsView.Bind(state.Effects);
            avatarView.Bind(state);

            bossView.Hide();
        }

        public void ShowBoss(Character boss)
        {
            var bossState = new CharacterState(boss);
            bossView.Bind(bossState.Health);
            bossView.Show();
        }

        public void HideBoss()
        {
            bossView.Hide();
        }

        private void OnDestroy()
        {
            state?.Dispose();
        }
    }
}
