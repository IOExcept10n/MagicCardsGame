using System;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Animators;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    internal class HealthView : MonoBehaviour
    {
        [SerializeField] private Image instantFill;
        [SerializeField] private Image delayedFill;
        [SerializeField] private TMP_Text label;

        private HealthAnimator animator;

        public void Bind(HealthModel model)
        {
            animator = new HealthAnimator(instantFill, delayedFill, label, model);
            animator.Bind();
        }
    }
}
