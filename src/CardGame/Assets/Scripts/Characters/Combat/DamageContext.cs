using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    public struct DamageContext
    {
        public float Amount;
        public DamageType Type;
        public GameObject Source;
        public bool IsCritical;
    }

    public enum DamageType
    {
        None = 0,
        Physical = 1,
    }
}