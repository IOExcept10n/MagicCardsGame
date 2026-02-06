using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class BasicAttack : SkillBase<BasicAttack>
    {
        public float attackRadius = 2f;
        public int damageAmount = 20;
        public LayerMask enemyLayer;

        // Насколько цель должна быть "впереди" (0 = полукруг, 0.5 = уже сектор)
        [Range(0f, 1f)]
        public float forwardDotThreshold = 0f;

        public override void Run(SkillContext context)
        {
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
                    attackable.ApplyDamage(new DamageContext
                    {
                        Source = context.Source,
                        Amount = damageAmount,
                        Type = DamageType.Physical,
                    });

                    anyHit = true;
                    Debug.Log($"Hit {col.name} for {damageAmount} damage.");
                }
            }

            if (!anyHit)
                Debug.Log("No targets hit.");

            Interrupt();
        }

        public override void Tick(float deltaTime) { }

#if UNITY_EDITOR
        // Визуализация в сцене
        public void DrawGizmos(Transform source, Vector2 direction)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(source.position, attackRadius);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(source.position, source.position + (Vector3)(direction.normalized * attackRadius));
        }
#endif
    }
}
