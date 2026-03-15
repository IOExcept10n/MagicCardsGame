using System;
using Cysharp.Threading.Tasks;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    [RequireComponent(typeof(HealthComponent))]
    public class LifecycleComponent : CharacterComponent
    {
        [SerializeField] private bool destroyOnDie;
        [SerializeField] private float destructionDelay;

        private GameObject lastDamageSource;

        private HealthComponent health;

        /// <summary>
        /// Happens when character is fallen and is getting to die.
        /// </summary>
        public event Action OnDying;

        /// <summary>
        /// Invoked when the character dies.
        /// </summary>
        public event Action OnDeath;

        /// <summary>
        /// Gets a value indicating whether the character is alive.
        /// </summary>
        public bool IsAlive { get; private set; } = true;
        
        /// <summary>
        /// Gets a health component related to the current character lifetime.
        /// </summary>
        public HealthComponent Health => health;

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            health = character.Get<HealthComponent>();
            health.OnDamage += ctx => lastDamageSource = ctx.Source;
            health.OnZeroHealth += OnZeroHealth;
        }

        private void OnZeroHealth()
        {
            OnDying?.Invoke();
            if (health.Current <= 0)
            {
                HandleDeath();
            }
        }

        private void HandleDeath()
        {
            if (!IsAlive) return;

            IsAlive = false;

            Character.Skills.InterruptAll();
            Character.ControlLock.LockAll();
            OnDeath?.Invoke();
            Character.Events.Publish<DeathEvent>(new(Character.gameObject, lastDamageSource));

            if (destroyOnDie)
            {
                UniTask.Delay(TimeSpan.FromSeconds(destructionDelay)).ContinueWith(() => Destroy(Character.gameObject)).Forget();
            }
        }

        public void Revive()
        {
            IsAlive = true;

            Character.ControlLock.Clear();
        }
    }
}
