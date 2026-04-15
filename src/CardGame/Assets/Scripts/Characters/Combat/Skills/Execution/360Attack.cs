using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class Attack360 : SkillBase<Attack360>
    {
        public float horrizontalAttackRange = 2f;
        public float verticalAttackRange = 1f;
        public float damagePerSecond = 20f;
        public LayerMask enemyLayer;
        public float attackDuration = 0.5f;


        private Character source;

        public override void Run(SkillContext context)
        {
            source = context.Source;
            source.ControlLock.Add(Control.ControlRestrictions.Skills); //test this later
        }

        public override void Tick(float deltaTime)
        {
            attackDuration -= deltaTime;

            if (attackDuration <= 0)
            {
                Debug.Log($"{source} finished 360 attack.");
                source.ControlLock.Remove(Control.ControlRestrictions.Skills);
                Interrupt();
            }
            else
            {
                Vector2 origin = source.transform.position;

                // Check for enemies in range
                var hits = Physics2D.OverlapBoxAll(origin, new Vector2(horrizontalAttackRange * 2, verticalAttackRange * 2), 0f, enemyLayer);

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
                    Debug.Log($"360 attack hit {uniqueHits.Count} unique targets.");
                }




                var damageContext = new DamageContext
                {
                    Type = DamageType.Physical,
                    Source = source.gameObject,
                    Amount = damagePerSecond * deltaTime, 
                    DeltaTime = deltaTime,
                    IsTimeBased = true
                };

                foreach (IDestructible enemy in uniqueHits)
                {
                    source.Combat.DealDamage(enemy, damageContext);
                }


                DrawDebugBoxRuntime(origin, new Vector2(horrizontalAttackRange * 2f, verticalAttackRange * 2f));
            }
        }


        private void DrawDebugBoxRuntime(Vector2 origin, Vector2 size)
        {
            Vector2 half = size / 2f;

            Vector2 topLeft = origin + new Vector2(-half.x, half.y);
            Vector2 topRight = origin + new Vector2(half.x, half.y);
            Vector2 bottomLeft = origin + new Vector2(-half.x, -half.y);
            Vector2 bottomRight = origin + new Vector2(half.x, -half.y);

            Debug.DrawLine(topLeft, topRight, Color.red);
            Debug.DrawLine(topRight, bottomRight, Color.red);
            Debug.DrawLine(bottomRight, bottomLeft, Color.red);
            Debug.DrawLine(bottomLeft, topLeft, Color.red);
        }
    }

}
