using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    /// <summary>
    /// ScriptableObject storing configurable health parameters for characters.
    /// </summary>
    [CreateAssetMenu(menuName = "Combat/Health Parameters")]
    public class HealthParameters : ScriptableObject
    {
        [SerializeField] private float maxHealth;

        /// <summary>
        /// Maximum health value for this configuration.
        /// </summary>
        public float MaxHealth => maxHealth;
    }
}
