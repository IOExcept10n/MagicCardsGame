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
        public Character Source { get; private set; }

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void InitializeAndLaunch(Vector2 direction, float speed, float damage, LayerMask enemyLayer, Character source, float mass)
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

            if (collision.gameObject == Source.gameObject)
            {
                return;
            }

            if (IsInLayerMask(collision, EnemyLayer))
            {
                if (collision.gameObject.TryGetComponent<IDestructible>(out var destructible))
                {
                    Source.Combat.DealDamage(destructible, new DamageContext
                    {
                        Amount = Mathf.RoundToInt(Damage),
                        Type = DamageType.Physical,
                        Source = Source.gameObject,
                        DeltaTime = 0f,
                        IsTimeBased = false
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
