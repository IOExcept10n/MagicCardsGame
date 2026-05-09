using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class LightningBolt : InstantSkillBase<LightningBolt>
    {
        [SerializeField] private float damage = 50f;
        [SerializeField] private LightningEffect lightningEffectPrefab;
        [SerializeField] private LayerMask enemyLayer;

        [SerializeField] private int maxTargets = 4;
        [SerializeField] private float chainRange = 5f;
        [SerializeField] private float firstHitRange = 5f;
        [SerializeField] private float delayBetweenHits = 0.05f;

        protected override void Perform(SkillContext context)
        {
            ChainLightningAsync(context).Forget();
        }

        private async UniTaskVoid ChainLightningAsync(SkillContext context)
        {
            Vector2 origin = context.Source.transform.position;
            Vector2 forward = context.Direction?.normalized ?? Vector2.right;

            HashSet<GameObject> hitTargets = new HashSet<GameObject>();

            var firstHit = FindFirstTarget(origin, forward, hitTargets);

            if (firstHit == null)
            {
                Debug.Log("Lightning Bolt found no targets.");
                return;
            }

            Strike(context, origin, firstHit, hitTargets);

            Vector2 lastPoint = firstHit.transform.position;

            for (int i = 1; i < maxTargets; i++)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(delayBetweenHits),
                    cancellationToken: context.Source.GetCancellationTokenOnDestroy());

                var nextHit = FindNextTarget(lastPoint, hitTargets);

                if (nextHit == null)
                {
                    Debug.Log($"Lightning Bolt chain ended after hitting {i} targets.");
                    break;
                }

                Strike(context, lastPoint, nextHit, hitTargets);

                lastPoint = nextHit.transform.position;
            }

        }

        private Collider2D FindFirstTarget(Vector2 origin, Vector2 direction, HashSet<GameObject> hitTargets)
        {
            var hits = Physics2D.RaycastAll(origin, direction, firstHitRange, enemyLayer);

            foreach (var hit in hits)
            {
                if (IsValidTarget(hit.collider, hitTargets))
                    return hit.collider;
            }

            return null;
        }

        private bool IsValidTarget(Collider2D collider, HashSet<GameObject> hitTargets)
        {
            if (collider == null)
            {
                return false;
            }

            if (hitTargets.Contains(collider.gameObject))
            {
                return false;
            }

            return collider.TryGetComponent<IDestructible>(out _);
        }

        private void Strike(SkillContext context, Vector2 startPoint, Collider2D target, HashSet<GameObject> hitTargets)
        {
            if (!target.TryGetComponent<IDestructible>(out var damageable))
                return;

            hitTargets.Add(target.gameObject);

            context.Source.Combat.DealDamage(damageable, new DamageContext
            {
                Amount = damage,
                Type = DamageType.Physical,
                Source = context.Source.gameObject,
                //DeltaTime = 0f,
                //IsTimeBased = false
            });

            var lightning = GameObject.Instantiate(lightningEffectPrefab);
            lightning.Draw(startPoint, target.transform.position);
        }

        private Collider2D FindNextTarget(Vector2 lastPoint, HashSet<GameObject> hitTargets)
        {
            var colliders = Physics2D.OverlapCircleAll(lastPoint, chainRange, enemyLayer);

            Collider2D closest = null;
            float closestDistance = float.MaxValue;

            foreach (var collider in colliders)
            {
                if (!IsValidTarget(collider, hitTargets))
                {
                    continue;
                }

                float distance = Vector2.Distance(lastPoint, collider.transform.position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = collider;
                }
            }

            return closest;
        }
    }
}
