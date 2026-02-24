using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions
{
    [Serializable]
    public class CameraShakeFeedbackAction : FeedbackAction
    {
        public const float LowShakeDuration = 0.5f;
        public const float MediumShakeDuration = 0.75f;
        public const float HighShakeDuration = 1f;

        [SerializeField] private CameraShake shake;

        public CameraShake Shake => shake;
        public override float Duration => Shake switch
        {
            CameraShake.None => 0,
            CameraShake.Small => LowShakeDuration,
            CameraShake.Medium => MediumShakeDuration,
            CameraShake.Large => HighShakeDuration,
            _ => 0,
        };
    }
}
