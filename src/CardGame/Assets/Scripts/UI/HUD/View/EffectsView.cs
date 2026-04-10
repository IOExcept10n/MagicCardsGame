using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Animators;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    internal class EffectsView : MonoBehaviour
    {
        [SerializeField] private EffectIconView prefab;
        [SerializeField] private Transform container;

        private EffectsAnimator animator;

        public void Bind(EffectsModel model)
        {
            animator = new EffectsAnimator(container, prefab, model);
            animator.Bind();
        }
    }
}
