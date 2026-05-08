using Cysharp.Threading.Tasks;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class HogChargeDashSkill : SkillBase<HogChargeDashSkill>
    {
        [SerializeField] private float damage = 10f;
        [SerializeField] private float hitRadius = 0.6f;
        [SerializeField] private LayerMask hitMask;

        [SerializeField] private EffectDefinition stunEffect;

        private Character source;

        private float elapsed;
        private float duration;

        private bool hasHit;

        protected override bool CanExecute(SkillContext context)
        {
            return context.Source.Movement is IDash { CanDash: true };
        }

        public override void Run(SkillContext context)
        {
            source = context.Source;

            elapsed = 0f;
            hasHit = false;

            var dash = source.Movement as IDash;
            duration = dash.DashParameters.Duration;

            var direction = context.Direction.GetValueOrDefault();

            dash.Dash(direction);
        }

        public override void Tick(float deltaTime)
        {
            elapsed += deltaTime;
            if (elapsed > duration)
            {
                ApplyStun();

                Interrupt();
            }

            if (hasHit)
                return;

            CheckHit();
        }

        private void CheckHit()
        {
            var pos = source.Transform.position;

            var hits = Physics2D.OverlapCircleAll(pos, hitRadius, hitMask);

            foreach (var hit in hits)
            {
                if (hit.gameObject == source.gameObject)
                    continue;

                if (hit.TryGetComponent<IDestructible>(out var destructible))
                {
                    source.Combat.DealDamage(destructible, damage);
                    hasHit = true;
                    break;
                }
            }
        }

        private void ApplyStun()
        {
            if (stunEffect == null || source.Effects == null)
                return;

            source.Effects.ApplyEffect(
                stunEffect,
                new EffectContext
                {
                    Level = 1,
                    Source = source
                });
        }
    }
}