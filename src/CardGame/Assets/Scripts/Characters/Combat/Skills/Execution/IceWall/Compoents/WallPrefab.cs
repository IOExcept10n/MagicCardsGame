using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame
{
    public class WallPrefab : MonoBehaviour, IDestructible
    {
        [SerializeField] private float health;
        public void ApplyDamage(DamageContext damage)
        {
            health -= damage.Amount;
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
