using DG.Tweening;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Animators
{
    internal class ManaAnimator
    {
        private readonly Image instant;
        private readonly Image fadeLayer;
        private readonly ManaModel model;

        private Tween fadeTween;

        public ManaAnimator(Image instant, Image fadeLayer, ManaModel model)
        {
            this.instant = instant;
            this.fadeLayer = fadeLayer;
            this.model = model;
        }

        public void Bind()
        {
            UpdateImmediate();
            model.OnChanged += OnChanged;
        }

        private void OnChanged()
        {
            float norm = Normalize(model.Current);

            instant.fillAmount = norm;

            fadeLayer.fillAmount = fadeLayer.fillAmount;

            fadeTween?.Kill();

            fadeTween = fadeLayer
                .DOFade(0f, 0.5f)
                .From(1f)
                .OnComplete(() =>
                {
                    fadeLayer.fillAmount = norm;
                    fadeLayer.color = Color.white;
                });
        }

        private void UpdateImmediate()
        {
            float norm = Normalize(model.Current);
            instant.fillAmount = norm;
            fadeLayer.fillAmount = norm;
        }

        private float Normalize(float v) => model.Max == 0 ? 0 : v / model.Max;
    }
}
