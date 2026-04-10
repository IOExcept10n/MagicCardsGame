using System;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Animators;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    internal class ManaView : MonoBehaviour
    {
        [SerializeField] private Image instantFill;
        [SerializeField] private Image fadeFill;
        [SerializeField] private TMP_Text label;

        private ManaModel model;
        private ManaAnimator animator;

        public void Bind(ManaModel model)
        {
            animator = new ManaAnimator(instantFill, fadeFill, model);
            animator.Bind();

            this.model = model;

            model.OnChanged += UpdateView;
            UpdateView();
        }

        private void OnDestroy()
        {
            if (model != null)
                model.OnChanged -= UpdateView;
        }

        private void UpdateView()
        {
            label.text = $"{model.Current} / {model.Max}";
        }
    }
}