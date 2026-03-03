using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    /// <summary>
    /// Contains information about a damage event.
    /// </summary>
    public struct DamageContext
    {
        /// <summary>
        /// Amount of damage to be applied.
        /// </summary>
        public float Amount;

        /// <summary>
        /// Type of damage (e.g., Physical, elemental).
        /// </summary>
        public DamageType Type;

        /// <summary>
        /// Source GameObject that caused the damage.
        /// </summary>
        public GameObject Source;

        /// <summary>
        /// Indicates whether this damage is a critical hit.
        /// </summary>
        public bool IsCritical;
    }

    /// <summary>
    /// Enumeration of possible damage types.
    /// </summary>
    public enum DamageType
    {
        /// <summary>
        /// No damage type.
        /// </summary>
        None = 0,

        /// <summary>
        /// Physical damage (melee or ranged attacks).
        /// </summary>
        Physical = 1,

        // TODO: add additional damage types as needed
    }
}
