using System;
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

        
        // Насколько цель должна быть "впереди" (0 = полукруг, 0.5 = уже сектор)
        [Range(0f, 1f)]
        public float forwardDotThreshold = 0f;

        protected override void Perform(SkillContext context)
        {
            Debug.Log($"{context.Source} is attacking towards {context.Direction}");
            Vector2 origin = context.Source.transform.position;
            Vector2 forward = context.Direction?.normalized ?? Vector2.right;

            var hits = Physics2D.OverlapCircleAll(origin, attackRadius, enemyLayer);

            bool anyHit = false;

            foreach (var col in hits)
            {
                if (col.attachedRigidbody == null)
                    continue;

                Vector2 toTarget = ((Vector2)col.transform.position - origin).normalized;
                float dot = Vector2.Dot(forward, toTarget);

                // Проверяем, что цель впереди
                if (dot < forwardDotThreshold)
                    continue;

                if (col.attachedRigidbody.gameObject.TryGetComponent<IDestructible>(out var attackable))
                {
                    context.Source.Combat.DealDamage(attackable, new DamageContext
                    {
                        Amount = damageAmount,
                        Type = DamageType.Physical,
                        Source = context.Source.gameObject,
                        DeltaTime = 0f,
                        IsTimeBased = false
                    });

                    anyHit = true;
                    Debug.Log($"Hit {col.name} for {damageAmount} damage.");
                }
            }

            if (!anyHit)
                Debug.Log("No targets hit.");
        }
    }
}
