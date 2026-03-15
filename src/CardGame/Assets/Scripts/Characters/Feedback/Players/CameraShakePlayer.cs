using Unity.Cinemachine;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    [RequireComponent(typeof(CinemachineCollisionImpulseSource))]
    public class CameraShakePlayer : FeedbackPlayer<CameraShakeFeedbackAction>
    {
        private CinemachineCollisionImpulseSource impulseSource;

        [SerializeField] private float minCooldown = 0.25f;

        [Header("Shake properties")]
        [SerializeField] [Range(0f, 10f)] private float lowShake = 1f;
        [SerializeField] [Range(0f, 10f)] private float mediumShake = 3f;
        [SerializeField] [Range(0f, 10f)] private float largeShake = 5f;

        private float cooldown;

        private void Awake()
        {
            impulseSource = GetComponent<CinemachineCollisionImpulseSource>();
        }

        protected override void OnPlay(CameraShakeFeedbackAction action)
        {
            if (cooldown <= 0)
                impulseSource.GenerateImpulseWithForce(GetForce(action.Shake));
            Debug.Log("Played camera shake");
        }

        protected override void OnStopAll()
        {
            // Nothing: camera shakes cannot be stopped.
        }

        protected override void Update()
        {
            base.Update();
            cooldown = Mathf.Max(0, cooldown - Time.deltaTime);
        }

        private float GetForce(CameraShake shake) => shake switch
        {
            CameraShake.None => 0,
            CameraShake.Small => lowShake,
            CameraShake.Medium => mediumShake,
            CameraShake.Large => largeShake,
            _ => 0,
        };
    }
}
