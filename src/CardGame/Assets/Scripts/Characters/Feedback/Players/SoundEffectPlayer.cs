using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundEffectPlayer : FeedbackPlayer<SoundEffectFeedbackAction>
    {
        [SerializeField] private float minCooldown = 0.25f;

        private AudioSource audioSource;

        private float cooldown;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        protected override void OnPlay(SoundEffectFeedbackAction action)
        {
            if (cooldown <= 0)
            {
                audioSource.PlayOneShot(action.Clip);
                cooldown = minCooldown;
            }
        }

        protected override void OnStopAll()
        {
            audioSource.Stop();
        }

        protected override void Update()
        {
            base.Update();
            cooldown = Mathf.Max(0, cooldown - Time.deltaTime);
        }
    }
}
