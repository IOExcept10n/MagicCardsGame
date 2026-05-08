using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Traps
{
    public abstract class TrapBase : MonoBehaviour
    {
        [SerializeField] private TargetLayers targetLayers;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (TryMatch(collision, out var character))
                OnActivate(character);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (TryMatch(collision, out var character))
                OnDeactivate(character);
        }

        protected abstract void OnActivate(Character target);

        protected virtual void OnDeactivate(Character target) { }

        private bool TryMatch(Collider2D collision, out Character character)
        {
            character = null;
            if (!collision.gameObject.TryGetComponent<Character>(out var c)) return false;
            if ((c.TargetLayers & targetLayers) != targetLayers) return false;
            character = c;
            return true;
        }
    }
}
