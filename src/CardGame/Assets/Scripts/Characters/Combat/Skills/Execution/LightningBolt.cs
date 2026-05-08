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
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            RaycastHit2D firstHit = default;
            IDestructible damageable = null;
            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                var d = hit.collider.GetComponentInParent<IDestructible>();
                if (d != null) { firstHit = hit; damageable = d; break; }
            }

            if (damageable != null)
            {
                context.Source.Combat.DealDamage(damageable, new DamageContext
                {
                    Amount = damage,
                    Type = DamageType.Physical,
                    Source = context.Source.gameObject,
                });
                var lightning = GameObject.Instantiate(lightningEffectPrefab);
                lightning.Draw(origin, firstHit.point);
            }
        }


    }
}
