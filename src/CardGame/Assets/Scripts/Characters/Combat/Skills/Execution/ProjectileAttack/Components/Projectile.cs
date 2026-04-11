using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    internal class Projectile : MonoBehaviour
    {
        public Vector2 Direction { get; set; }
        public float Speed { get; set; }
        public float Damage { get; set; }
        public LayerMask EnemyLayer { get; set; }

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void InitializeAndLaunch(Vector2 direction, float speed, float damage, LayerMask enemyLayer)
        {
            Direction = direction;
            Speed = speed;
            Damage = damage;
            EnemyLayer = enemyLayer;

            if (rb != null)
            {
                rb.AddForce(Direction.normalized * Speed, ForceMode2D.Impulse);
            }
        }



        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log($"{gameObject.name} hit {collision.gameObject.name}!");
            if (((1 << collision.gameObject.layer) & EnemyLayer) != 0)
            {
                if (collision.gameObject.TryGetComponent<IDestructible>(out var destructible))
                {
                    destructible.ApplyDamage(new DamageContext
                    {
                        Source = gameObject,
                        Amount = Damage,
                        Type = DamageType.Physical,
                    });
                }

                Destroy(gameObject);
            }

            // Optionally, destroy the projectile on any collision (even with non-enemies) or destroy after a certain time to prevent it from flying indefinitely.
            Destroy(gameObject, 5f); // Destroy after 5 seconds if it doesn't hit anything

            //пока пролетает сквозь стены, можно добавить проверку на слой стен и уничтожать при столкновении с ними
        }
    }
}
