using System;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class LightningBolt : InstantSkillBase<LightningBolt>
    {
        [SerializeField] private float damage = 50f;
        [SerializeField] private LightningEffect lightningEffectPrefab;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float chainRange = 3f;
        [SerializeField] private float firstHitRange = 5f;

        protected override void Perform(SkillContext context)
        {
            Vector2 origin = context.Source.transform.position;
            Vector2 forward = context.Direction?.normalized ?? Vector2.right;

            var hits = Physics2D.RaycastAll(origin, forward, firstHitRange, enemyLayer);

            var firstHit = Array.Find(hits, hit => hit.collider.gameObject.TryGetComponent<IDestructible>(out _));

            if (firstHit.collider != null && (firstHit.collider.gameObject.TryGetComponent<IDestructible>(out var damageable)))
            {
                context.Source.Combat.DealDamage(damageable, new DamageContext
                {
                    Amount = damage,
                    Type = DamageType.Physical,
                    Source = context.Source.gameObject,
                    DeltaTime = 0f,
                    IsTimeBased = false
                });
                // Instantiate lightning effect
                var lightning = GameObject.Instantiate(lightningEffectPrefab);
                lightning.Draw(origin, firstHit.point);
                // Optionally, you could add logic to chain to additional targets here
            }
        }


    }
}
