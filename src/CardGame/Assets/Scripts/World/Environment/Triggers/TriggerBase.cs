using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Triggers
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class TriggerBase : MonoBehaviour
    {
        [SerializeField] protected TargetLayers targetLayers = TargetLayers.Player;
        [Tooltip("If enabled, fires only the first time a matching character enters. Otherwise fires on every entry.")]
        [SerializeField] protected bool triggerOnce;

        private readonly HashSet<Character> inside = new();
        private Collider2D triggerCollider;
        private bool hasFired;

        protected Collider2D TriggerCollider => triggerCollider;
        protected bool HasFired => hasFired;

        protected virtual void Awake()
        {
            triggerCollider = GetComponent<Collider2D>();
        }

        protected virtual void OnDisable()
        {
            inside.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggerOnce && hasFired) return;
            if (!Matches(other, out var character)) return;
            if (!inside.Add(character)) return;
            if (!IsStillInside(character)) return;

            hasFired = true;
            OnCharacterEntered(character);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!Matches(other, out var character)) return;
            if (IsStillInside(character)) return;
            if (!inside.Remove(character)) return;

            OnCharacterExited(character);
        }

        protected virtual void OnCharacterEntered(Character character) { }
        protected virtual void OnCharacterExited(Character character) { }

        private bool Matches(Collider2D other, out Character character)
        {
            if (!other.TryGetComponent(out character)) return false;
            return (character.TargetLayers & targetLayers) != 0;
        }

        private bool IsStillInside(Character character)
        {
            if (triggerCollider == null) return false;

            var colliders = character.GetComponents<Collider2D>();
            foreach (var col in colliders)
            {
                if (col.IsTouching(triggerCollider))
                    return true;
            }
            return false;
        }
    }
}
