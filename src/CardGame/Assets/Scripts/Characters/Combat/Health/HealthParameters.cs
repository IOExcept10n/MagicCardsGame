using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    [CreateAssetMenu(menuName = "Combat/Health Parameters")]
    public class HealthParameters : ScriptableObject
    {
        [SerializeField] private float maxHealth;

        public float MaxHealth => maxHealth;
    }
}
