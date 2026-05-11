using System;
using System.Collections.Generic;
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
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            RaycastHit2D firstHit = default;
            IDestructible firstDamageable = null;
            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                if (hit.collider.TryGetComponent<IDestructible>(out var d)) { firstHit = hit; firstDamageable = d; break; }
            }

            if (firstDamageable == null) return;

            var hitColliders = new HashSet<Collider2D> { firstHit.collider };
            DealDamageAndDraw(context, firstDamageable, origin, firstHit.point);

            Vector2 chainOrigin = firstHit.collider.transform.position;

            for (int i = 1; i < maxTargets; i++)
            {
                Collider2D nextCollider = null;
                IDestructible nextDamageable = null;
                float closestDist = float.MaxValue;

                foreach (var col in Physics2D.OverlapCircleAll(chainOrigin, chainRange, enemyLayer))
                {
                    if (col == null || hitColliders.Contains(col)) continue;
                    if (!col.TryGetComponent<IDestructible>(out var d)) continue;
                    float dist = Vector2.Distance(chainOrigin, (Vector2)col.transform.position);
                    if (dist < closestDist) { closestDist = dist; nextCollider = col; nextDamageable = d; }
                }

                if (nextDamageable == null) break;

                hitColliders.Add(nextCollider);
                Vector2 nextPos = nextCollider.transform.position;
                DealDamageAndDraw(context, nextDamageable, chainOrigin, nextPos);
                chainOrigin = nextPos;
            }
        }

        private void DealDamageAndDraw(SkillContext context, IDestructible target, Vector2 from, Vector2 to)
        {
            context.Source.Combat.DealDamage(target, new DamageContext
            {
                Amount = damage,
                Type = DamageType.Physical,
                Source = context.Source.gameObject,
            });
            GameObject.Instantiate(lightningEffectPrefab).Draw(from, to);
        }
    }
}
