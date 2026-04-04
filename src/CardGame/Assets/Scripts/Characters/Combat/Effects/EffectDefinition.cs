using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    [CreateAssetMenu(menuName = "Combat/Effect Definiton")]
    public class EffectDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private float duration;
        [SerializeField] private EffectPrototype effectPrefab; // TODO: make fabric
        [SerializeField] private EffectStackingPolicy stackingPolicy;

        public string Id => id;

        public float Duration => duration;

        public EffectStackingPolicy StackingPolicy => stackingPolicy;

        public IEffectInstance CreateInstance() => effectPrefab.CreateEffect();
    }

    /// <summary>
    /// Represents an action to do with effect when another effect instance is already applied.
    /// </summary>
    [Serializable]
    public enum EffectStackingPolicy
    {
        /// <summary>
        /// Always use new effect.
        /// </summary>
        None,

        /// <summary>
        /// Updates effect duration/level.
        /// </summary>
        Refresh,

        /// <summary>
        /// Replaces the old one.
        /// </summary>
        Replace,

        /// <summary>
        /// Is ignored when the old one exists.
        /// </summary>
        Ignore
    }
}
