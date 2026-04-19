using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class EnemyExplosion : InstantSkillBase<EnemyExplosion>
    {
        public LayerMask enemyLayer;
        public GameObject explosionPrefab; //в будущем для эффекта мб
        public float explosionRadius = 5f;
        public float explosionDamage = 100f;

        private Vector3 explosionPosition;
        protected override bool CanExecute(SkillContext context) => context.Target.TryGetComponent<IDestructible>(out _);

        protected override void Perform(SkillContext context)
        {
            var destructible = context.Target.GetComponent<IDestructible>();
            explosionPosition = context.Target.transform.position;

            #if UNITY_EDITOR
            DebugDraw.DrawCircle(explosionPosition, explosionRadius, 32, Color.red, 1f);
            #endif

            var hits = Physics2D.OverlapCircleAll(explosionPosition, explosionRadius, enemyLayer);

            HashSet<IDestructible> uniqueHits = new HashSet<IDestructible>();

            foreach (Collider2D enemy in hits)
            {
                if (enemy.TryGetComponent<IDestructible>(out var damageable))
                {
                    uniqueHits.Add(damageable);
                }
            }

            if (uniqueHits.Count > 0)
            {
                Debug.Log($"Explosion attack hit {uniqueHits.Count} unique targets.");
            }

            foreach (var target in uniqueHits)
            {
                context.Source.Combat.DealDamage(target, new DamageContext
                {
                    Amount = Mathf.RoundToInt(explosionDamage),
                    Type = DamageType.Physical,
                    Source = context.Source.gameObject,
                    DeltaTime = 0f,
                    IsTimeBased = false
                });
            }
        }



    }
}
