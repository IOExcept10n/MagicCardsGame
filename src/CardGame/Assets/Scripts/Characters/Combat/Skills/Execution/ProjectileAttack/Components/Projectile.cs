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
        public GameObject Source { get; private set; }

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void InitializeAndLaunch(Vector2 direction, float speed, float damage, LayerMask enemyLayer, GameObject source, float mass)
        {
            Direction = direction;
            Speed = speed;
            Damage = damage;
            EnemyLayer = enemyLayer;
            Source = source;

            if (rb != null)
            {
                rb.mass = mass;
                rb.AddForce(Direction.normalized * Speed, ForceMode2D.Impulse);
            }
            else
            {
                Debug.LogError("Projectile is missing Rigidbody2D component!");
            }
            Destroy(gameObject, 5f); // Destroy after 5 seconds if it doesn't hit anything
        }



        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log($"{gameObject.name} hit {collision.gameObject.name}!");

            if (collision.gameObject == Source)
            {
                return;
            }

            if (IsInLayerMask(collision, EnemyLayer))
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
            }

            Destroy(gameObject);
        }

        private bool IsInLayerMask(Collider2D collision, LayerMask layer)
        {
            return ((1 << collision.gameObject.layer) & layer) != 0;
        }

    }
}
