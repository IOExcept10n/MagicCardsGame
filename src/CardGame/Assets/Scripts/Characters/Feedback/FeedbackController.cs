using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Profiles;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback
{
    /// <summary>
    /// Controls all feedback actions for a character using a base profile and optional overlay profiles.
    /// </summary>
    public class FeedbackController : CharacterComponent
    {
        private readonly List<FeedbackProfile> overlayProfiles = new();

        [Header("Profile")]
        [SerializeField] private FeedbackProfile baseFeedbackProfile;

        [Header("Players")]
        [SerializeField] private AnimationPlayer animationPlayer;
        [SerializeField] private CameraShakePlayer cameraShakePlayer;
        [SerializeField] private PostprocessingPlayer postprocessingPlayer;
        [SerializeField] private SoundEffectPlayer soundEffectPlayer;
        [SerializeField] private VisualEffectPlayer visualEffectPlayer;

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            Subscribe(character.Events);
        }

        private void OnDestroy()
        {
            if (TryGetComponent<Character>(out var character)) 
                Unsubscribe(character.Events);
        }

        public void AddOverlayProfile(FeedbackProfile profile)
        {
            if (!overlayProfiles.Contains(profile))
                overlayProfiles.Insert(0, profile);
        }

        public bool PlayFeedback(FeedbackDefinition feedback)
        {
            if (feedback.IsNullOrEmpty())
                return false;

            foreach (var action in feedback.Actions)
                PlayFeedbackAction(action);

            return true;
        }

        public void PlayFeedbackAction(FeedbackAction action) => (action switch
        {
            AnimationFeedbackAction animation => PlayEffect(animationPlayer, animation),
            CameraShakeFeedbackAction cameraShake => PlayEffect(cameraShakePlayer, cameraShake),
            PostprocessingFeedbackAction postprocessing => PlayEffect(postprocessingPlayer, postprocessing),
            SoundEffectFeedbackAction soundEffect => PlayEffect(soundEffectPlayer, soundEffect),
            VisualEffectFeedbackAction visualEffect => PlayEffect(visualEffectPlayer, visualEffect),
            _ => action,
        }).Pass();

        public bool RemoveOverlayProfile(FeedbackProfile profile) => overlayProfiles.Remove(profile);

        public void Subscribe(GameplayEventBus eventBus)
        {
            eventBus.Subscribe<DamageTakenEvent>(OnDamageTaken);
            eventBus.Subscribe<DashStartedEvent>(OnDashStarted);
            eventBus.Subscribe<DeathEvent>(OnDeath);
            eventBus.Subscribe<EffectAppliedEvent>(OnEffectApplied);
            eventBus.Subscribe<HealedEvent>(OnHealed);
            eventBus.Subscribe<JumpStartedEvent>(OnJumpStarted);
            eventBus.Subscribe<LandedEvent>(OnLanded);
            eventBus.Subscribe<SkillStartedEvent>(OnSkillStarted);
            eventBus.Subscribe<TeleportStartedEvent>(OnTeleportStarted);
            eventBus.Subscribe<TeleportEndedEvent>(OnTeleportEnded);
        }

        public void Unsubscribe(GameplayEventBus eventBus)
        {
            eventBus.Unsubscribe<DamageTakenEvent>(OnDamageTaken);
            eventBus.Unsubscribe<DashStartedEvent>(OnDashStarted);
            eventBus.Unsubscribe<DeathEvent>(OnDeath);
            eventBus.Unsubscribe<EffectAppliedEvent>(OnEffectApplied);
            eventBus.Unsubscribe<HealedEvent>(OnHealed);
            eventBus.Unsubscribe<JumpStartedEvent>(OnJumpStarted);
            eventBus.Unsubscribe<LandedEvent>(OnLanded);
            eventBus.Unsubscribe<SkillStartedEvent>(OnSkillStarted);
            eventBus.Unsubscribe<TeleportStartedEvent>(OnTeleportStarted);
            eventBus.Unsubscribe<TeleportEndedEvent>(OnTeleportEnded);
        }

        #region Handlers

        private void OnDamageTaken(DamageTakenEvent @event) => 
            PlayConditionalFeedback(
                @event, 
                (p, e) => e switch
                {
                    { Amount: 0 } => p.Combat.DamageAbsorbedFeedback,
                    { Amount: < 0 } => p.Combat.HealFeedback,
                    { IsCritical: true } => p.Combat.CriticalHitFeedback,
                    _ => p.Combat.HitFeedback,
                });

        private void OnDashStarted(DashStartedEvent @event) => PlayGeneralFeedback(p => p.Movement.DashFeedback);

        private void OnDeath(DeathEvent @event) => PlayGeneralFeedback(p => p.Combat.DeathFeedback);

        private void OnEffectApplied(EffectAppliedEvent @event)
        {
            // TODO
        }

        private void OnHealed(HealedEvent @event) => PlayGeneralFeedback(p => p.Combat.HealFeedback);

        private void OnJumpStarted(JumpStartedEvent @event) => PlayGeneralFeedback(p => p.Movement.JumpFeedback);

        private void OnLanded(LandedEvent @event) => PlayGeneralFeedback(p => p.Movement.LandFeedback);

        private void OnSkillStarted(SkillStartedEvent @event) =>
            PlayFeedback(ResolveInLayers(@event, (p, e) => p.Skills.ActionOverrides.TryGetValue(e.Skill, out var v) ? v : null) ?? @event.Skill.DefaultFeedback);

        private void OnTeleportEnded(TeleportEndedEvent @event) => PlayGeneralFeedback(p => p.Movement.TeleportEndFeedback);

        private void OnTeleportStarted(TeleportStartedEvent @event) => PlayGeneralFeedback(p => p.Movement.TeleportStartFeedback);

        #endregion Handlers

        private void PlayConditionalFeedback<T>(T eventValue, Func<FeedbackProfile, T, FeedbackDefinition> resolver) =>
            PlayFeedback(ResolveInLayers(eventValue, resolver));

        private void PlayGeneralFeedback(Func<FeedbackProfile, FeedbackDefinition> retreivalFunction)
        {
            for (int i = 0; i < overlayProfiles.Count; i++)
            {
                var result = retreivalFunction(overlayProfiles[i]);
                if (!result.IsNullOrEmpty())
                    PlayFeedback(result);
            }
            PlayFeedback(retreivalFunction(baseFeedbackProfile));
        }

        private FeedbackDefinition ResolveInLayers<T>(T value, Func<FeedbackProfile, T, FeedbackDefinition> retreivalFunction)
        {
            for (int i = 0; i < overlayProfiles.Count; i++)
            {
                var result = retreivalFunction(overlayProfiles[i], value);
                if (!result.IsNullOrEmpty())
                    return result;
            }
            Debug.Assert(baseFeedbackProfile != null, "BaseFeedbackProfile is not assigned");
            return retreivalFunction(baseFeedbackProfile, value);
        }


        private TAction PlayEffect<TAction>(IFeedbackPlayer<TAction> player, TAction action) where TAction : FeedbackAction
        {
            if (player == null)
            {
                Debug.LogWarning($"The player for type {typeof(TAction).Name} is not set. Skipping play.");
                return action;
            }
            player.Play(action);
            return action;
        }
    }
}