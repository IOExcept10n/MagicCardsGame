using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive
{
    public class PlayerInteractor : MonoBehaviour
    {
        private readonly List<IInteractable> available = new();

        [SerializeField] private Character player;

        [Header("Refresh")]
        [SerializeField]
        [Min(0.05f)]
        private float refreshInterval = 0.1f;

        private float _refreshTimer;

        public IInteractable Current { get; private set; }

        public event Action<IInteractable> OnCurrentChanged;

        private void Update()
        {
            _refreshTimer -= Time.deltaTime;

            if (_refreshTimer <= 0f)
            {
                _refreshTimer = refreshInterval;
                Recalculate();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IInteractable>(out var interactable))
            {
                available.Add(interactable);
                Recalculate();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<IInteractable>(out var interactable))
            {
                available.Remove(interactable);
                Recalculate();
            }
        }

        private void Recalculate()
        {
            var newCurrent = available
                .Where(x => x.CanInteract(player))
                .OrderByDescending(x => x.Priority)
                .ThenBy(x => DistanceTo(x))
                .FirstOrDefault();

            if (newCurrent != Current)
            {
                Current = newCurrent;
                OnCurrentChanged?.Invoke(Current);
            }
        }

        private float DistanceTo(IInteractable x) => Vector3.SqrMagnitude(x.Position - transform.position);

        public void TryInteract()
        {
            Current?.Interact(player);
        }
    }
}
