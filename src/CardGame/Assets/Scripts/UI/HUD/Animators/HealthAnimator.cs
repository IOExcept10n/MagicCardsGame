using DG.Tweening;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Animators
{
    internal class HealthAnimator
    {
        private readonly Image instant;
        private readonly Image delayed;
        private readonly TMP_Text label;
        private readonly HealthModel model;

        private float displayed;
        private Tween delayedTween;

        public HealthAnimator(Image instant, Image delayed, TMP_Text label, HealthModel model)
        {
            this.instant = instant;
            this.delayed = delayed;
            this.label = label;
            this.model = model;
        }

        public void Bind()
        {
            displayed = model.Current;
            UpdateImmediate();

            model.OnChanged += OnChanged;
        }

        private void OnChanged()
        {
            float newValue = model.Current;

            instant.fillAmount = Normalize(newValue);

            if (newValue < displayed)
            {
                delayedTween?.Kill();

                instant.DOColor(Color.red, 0.1f).SetLoops(2, LoopType.Yoyo);

                delayedTween = DOTween.To(
                    () => delayed.fillAmount,
                    x => delayed.fillAmount = x,
                    Normalize(newValue),
                    0.4f
                ).SetEase(Ease.OutCubic);
            }
            else
            {
                delayed.fillAmount = Normalize(newValue);
            }

            displayed = newValue;
            UpdateLabel();
        }

        private void UpdateImmediate()
        {
            float norm = Normalize(displayed);
            instant.fillAmount = norm;
            delayed.fillAmount = norm;
            UpdateLabel();
        }

        private float Normalize(float value) => value / model.Max;

        private void UpdateLabel()
        {
            label.text = $"{model.Current} / {model.Max}";
        }
    }
}
