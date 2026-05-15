using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Drops
{
    [RequireComponent(typeof(LifecycleComponent))]
    public class EnemyDropTable : CharacterComponent
    {
        [Serializable]
        public class DropEntry
        {
            public GameObject prefab;
            [Min(0f)] public float weight = 1f;
            [Range(0f, 1f)] public float chance = 1f;
        }

        [SerializeField] private bool alwaysDropSpirit = true;
        [SerializeField] private GameObject spiritPrefab;
        [SerializeField] private List<DropEntry> entries = new();
        [Min(0)][SerializeField] private int rolls = 1;
        [SerializeField] private Vector2 dropOffset;

        private LifecycleComponent lifecycle;

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            lifecycle = character.Lifecycle;
            if (lifecycle != null) lifecycle.OnDeath += HandleDeath;
        }

        private void OnDestroy()
        {
            if (lifecycle != null) lifecycle.OnDeath -= HandleDeath;
        }

        private void HandleDeath()
        {
            var rng = Character.CharacterContext?.Rng;
            Vector2 origin = (Vector2)transform.position + dropOffset;

            if (alwaysDropSpirit && spiritPrefab != null)
                Instantiate(spiritPrefab, origin, Quaternion.identity);

            for (int i = 0; i < rolls; i++)
                TryRollOnce(rng, origin);
        }

        private void TryRollOnce(DeterministicRng rng, Vector2 origin)
        {
            if (entries.Count == 0) return;

            var hits = new List<DropEntry>();
            float totalWeight = 0f;
            foreach (var entry in entries)
            {
                if (entry?.prefab == null) continue;
                float roll = rng != null ? rng.Range(0f, 1f) : UnityEngine.Random.value;
                if (roll <= entry.chance)
                {
                    hits.Add(entry);
                    totalWeight += entry.weight;
                }
            }

            if (hits.Count == 0 || totalWeight <= 0f) return;

            float pick = rng != null ? rng.Range(0f, totalWeight) : UnityEngine.Random.value * totalWeight;
            float cursor = 0f;
            foreach (var entry in hits)
            {
                cursor += entry.weight;
                if (pick <= cursor)
                {
                    Instantiate(entry.prefab, origin, Quaternion.identity);
                    return;
                }
            }

            Instantiate(hits[hits.Count - 1].prefab, origin, Quaternion.identity);
        }
    }
}
