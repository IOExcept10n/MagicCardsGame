using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    /// <summary>
    /// Component managing a character's health, damage, and healing.
    /// </summary>
    public class HealthComponent :
        CharacterComponent,
        IReadOnlyHealth,
        IDestructible,
        IHealable
    {
        private static readonly DescendingPriorityHealthLayerComparer _healthLayerComparer = new();

        [SerializeField] private HealthParameters parameters;

        private readonly List<IHealthLayer> layers = new();

        /// <summary>
        /// Invoked when the component receives damage.
        /// <br/>
        /// Provides the <see cref="DamageContext"/> describing the damage.
        /// </summary>
        public event Action<DamageContext> OnDamage;

        /// <summary>
        /// Invoked when the total health reaches zero (before death event).
        /// </summary>
        public event Action OnZeroHealth;

        /// <summary>
        /// Invoked when the component receives healing.
        /// <br/>
        /// Provides the actual amount healed.
        /// </summary>
        public event Action<float> OnHeal;

        /// <summary>
        /// Current total health across all layers.
        /// </summary>
        public float Current => layers.Sum(l => l.Current);

        /// <summary>
        /// Maximum health of base layers only.
        /// </summary>
        public float Max => layers.OfType<BaseHealthLayer>().Sum(l => l.Max);

        /// <summary>
        /// Normalized health value between 0 and 1.
        /// </summary>
        public float Normalized => Current / Max;

        /// <summary>
        /// Initializes the health component and adds the base health layer.
        /// </summary>
        public override void Initialize(Character character)
        {
            base.Initialize(character);
            layers.Add(new BaseHealthLayer(parameters.MaxHealth));
        }

        /// <summary>
        /// Applies incoming damage to all health layers in priority order.
        /// <br/>
        /// Invokes <see cref="OnDamage"/>, <see cref="OnZeroHealth"/>, and <see cref="OnDeath"/> events as appropriate.
        /// </summary>
        /// <param name="damage">Damage context describing amount, type, and source.</param>
        public void ApplyDamage(DamageContext damage)
        {
            float remaining = damage.Amount;

            foreach (var layer in layers)
            {
                remaining = layer.AbsorbDamage(remaining, damage);
                if (remaining <= 0f)
                    break;
            }

            OnDamage?.Invoke(damage);
            BroadcastEvent(new DamageTakenEvent(gameObject, damage.Source, (int)(damage.Amount - remaining), damage.IsCritical));

            if (Current <= 0f)
            {
                OnZeroHealth?.Invoke();
            }
        }

        /// <summary>
        /// Heals all health layers in order.
        /// <br/>
        /// Invokes <see cref="OnHeal"/> event with the actual healed amount.
        /// </summary>
        /// <param name="amount">Amount of health to restore.</param>
        public void Heal(float amount)
        {
            float remaining = amount;

            foreach (var layer in layers)
                remaining = layer.Heal(remaining);

            OnHeal?.Invoke(amount - remaining);
            BroadcastEvent(new HealedEvent(gameObject, gameObject, (int)(amount - remaining)));
        }

        /// <summary>
        /// Adds a new health layer in priority order.
        /// </summary>
        /// <param name="layer">Health layer to add.</param>
        public void AddHealthLayer(IHealthLayer layer) => layers.Insert(layers.BinarySearch(layer, _healthLayerComparer), layer);

        /// <summary>
        /// Removes a health layer.
        /// </summary>
        /// <param name="layer">Health layer to remove.</param>
        /// <returns>True if the layer was removed, false otherwise.</returns>
        public bool RemoveHealthLayer(IHealthLayer layer) => layers.Remove(layer);

        /// <summary>
        /// Compares health layers by descending priority (higher priority layers are applied first).
        /// </summary>
        private class DescendingPriorityHealthLayerComparer : IComparer<IHealthLayer>
        {
            public int Compare(IHealthLayer x, IHealthLayer y)
            {
                return y.Priority.CompareTo(x.Priority);
            }
        }
    }
}
