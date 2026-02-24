using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    [Serializable]
    public class VisualEffectFeedbackAction : FeedbackAction
    {
        [SerializeField] private GameObject particleSystemPrefab;
        [SerializeField] private bool attachToSource;
        [SerializeField] private float duration;

        public GameObject ParticleSystemPrefab => particleSystemPrefab;

        public bool AttachToSource => attachToSource;

        public override float Duration => duration;
    }
}
