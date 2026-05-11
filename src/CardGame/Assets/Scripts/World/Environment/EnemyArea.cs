using System;
using System.Collections;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyArea : MonoBehaviour
    {
        [SerializeField] private TargetLayers enemyMask = TargetLayers.Enemy | TargetLayers.EnemySummon;
        [SerializeField] private float rescanInterval = 0.5f;

        private readonly HashSet<Character> tracked = new();
        private readonly Dictionary<Character, Action> deathHandlers = new();
        private Collider2D zone;

        public bool IsClear => tracked.Count == 0;

        public event Action OnCleared;

        private void Awake()
        {
            zone = GetComponent<Collider2D>();
        }

        private void OnEnable()
        {
            StartCoroutine(RescanLoop());
        }

        private void OnDisable()
        {
            foreach (var pair in deathHandlers)
                if (pair.Key != null && pair.Key.Lifecycle != null)
                    pair.Key.Lifecycle.OnDeath -= pair.Value;
            deathHandlers.Clear();
            tracked.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var c) && Matches(c)) Track(c);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var c)) Untrack(c);
        }

        private bool Matches(Character c) => (c.TargetLayers & enemyMask) != 0;

        private void Track(Character c)
        {
            if (c.Lifecycle == null || !c.IsAlive) return;
            if (!tracked.Add(c)) return;

            Action onDeath = () => Untrack(c);
            c.Lifecycle.OnDeath += onDeath;
            deathHandlers[c] = onDeath;
        }

        private void Untrack(Character c)
        {
            if (c == null) return;
            if (!tracked.Remove(c)) return;

            if (deathHandlers.TryGetValue(c, out var handler))
            {
                if (c.Lifecycle != null) c.Lifecycle.OnDeath -= handler;
                deathHandlers.Remove(c);
            }

            if (tracked.Count == 0) OnCleared?.Invoke();
        }

        private IEnumerator RescanLoop()
        {
            var wait = new WaitForSeconds(rescanInterval);
            while (enabled)
            {
                Rescan();
                yield return wait;
            }
        }

        private void Rescan()
        {
            if (zone == null) return;
            var bounds = zone.bounds;

            var hits = Physics2D.OverlapBoxAll(bounds.center, bounds.size, 0f);
            var seen = new HashSet<Character>();

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<Character>(out var c) && Matches(c))
                {
                    seen.Add(c);
                    if (!tracked.Contains(c)) Track(c);
                }
            }

            var stale = new List<Character>();
            foreach (var c in tracked)
                if (c == null || !seen.Contains(c)) stale.Add(c);
            foreach (var c in stale) Untrack(c);
        }
    }
}
