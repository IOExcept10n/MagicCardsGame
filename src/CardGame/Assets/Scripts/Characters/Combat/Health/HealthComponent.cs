using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    internal class HealthComponent :
        CharacterComponent,
        IReadOnlyHealth,
        IDestructible,
        IHealable
    {
        private static DescendingPriorityHealthLayerComparer _healthLayerComparer = new();

        [SerializeField] private HealthParameters parameters;

        private readonly List<IHealthLayer> layers = new();

        public event Action<DamageContext> OnDamage;

        public event Action OnZeroHealth;

        public event Action OnDeath;

        public event Action<float> OnHeal;

        public float Current => layers.Sum(l => l.Current);
        public float Max => layers.OfType<BaseHealthLayer>().Sum(l => l.Max);
        public float Normalized => Current / Max;
        public bool IsAlive => Current > 0;

        protected override void Awake()
        {
            base.Awake();
            layers.Add(new BaseHealthLayer(parameters.MaxHealth));
        }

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
                if (Current <= 0f)
                {
                    OnDeath?.Invoke();
                    BroadcastEvent(new DeathEvent(gameObject, damage.Source));
                }
            }
        }

        public void Heal(float amount)
        {
            float remaining = amount;

            foreach (var layer in layers)
                remaining = layer.Heal(remaining);

            OnHeal?.Invoke(amount - remaining);
            BroadcastEvent(new HealedEvent(gameObject, gameObject, (int)(amount - remaining)));
        }

        public void AddHealthLayer(IHealthLayer layer) => layers.Insert(layers.BinarySearch(layer, _healthLayerComparer), layer);

        public bool RemoveHealthLayer(IHealthLayer layer) => layers.Remove(layer);

        private class DescendingPriorityHealthLayerComparer : IComparer<IHealthLayer>
        {
            public int Compare(IHealthLayer x, IHealthLayer y)
            {
                return y.Priority.CompareTo(x.Priority);
            }
        }
    }
}