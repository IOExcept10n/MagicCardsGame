using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana
{
    /// <summary>
    /// ScriptableObject storing configurable mana parameters for characters.
    /// </summary>
    [CreateAssetMenu(menuName = "Combat/Mana Parameters")]
    public class ManaParameters : ScriptableObject
    {
        [SerializeField] private int maxMana;

        /// <summary>
        /// Maximum mana value for this configuration.
        /// </summary>
        public int MaxMana => maxMana;
    }
}
