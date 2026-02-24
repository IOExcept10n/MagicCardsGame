using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    [RequireComponent(typeof(Animator))]
    public class AnimationPlayer : FeedbackPlayer<AnimationFeedbackAction>
    {
        public const string AnimationStopTrigger = "Animation Stop";

        private Animator animator;

        protected override void OnPlay(AnimationFeedbackAction action)
        {
            animator.SetTrigger(action.Trigger);
        }

        protected override void OnStopAll()
        {
            animator.SetTrigger(AnimationStopTrigger);
        }

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }
    }
}
