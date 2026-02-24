using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    [Serializable]
    public class SoundEffectFeedbackAction : FeedbackAction
    {
        [SerializeField] private AudioClip clip;

        public AudioClip Clip => clip;
        public override float Duration => clip.length;
    }
}
