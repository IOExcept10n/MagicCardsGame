using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class BasicAttack : InstantSkillBase<BasicAttack>
    {
        public float attackRadius = 2f;
        public int damageAmount = 20;
        public LayerMask enemyLayer;

        [Range(0f, 1f)]
        public float forwardDotThreshold = 0f;

        protected override void Perform(SkillContext context)
        {
            Debug.Log($"{context.Source} is attacking towards {context.Direction}");
            Vector2 origin = context.Source.transform.position;
            Vector2 forward = context.Direction?.normalized ?? Vector2.right;

            var hits = Physics2D.OverlapCircleAll(origin, attackRadius, enemyLayer);

            bool anyHit = false;

            var processed = new HashSet<Rigidbody2D>();

            foreach (var col in hits)
            {
                var rb = col.attachedRigidbody;
                if (rb == null)
                    continue;

                if (!processed.Add(rb))
                    continue;

                Vector2 toTarget = (rb.position - origin).normalized;
                float dot = Vector2.Dot(forward, toTarget);

                if (dot < forwardDotThreshold)
                    continue;

                if (rb.TryGetComponent<IDestructible>(out var attackable))
                {
                    context.Source.Combat.DealDamage(attackable, damageAmount);

                    anyHit = true;
                    Debug.Log($"Hit {rb.name} for {damageAmount} damage.");
                }
            }

            if (!anyHit)
                Debug.Log("No targets hit.");
        }
    }
}
