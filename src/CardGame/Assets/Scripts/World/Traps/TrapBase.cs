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
            if (collision.gameObject.TryGetComponent<Character>(out var character) && (character.TargetLayers & targetLayers) == targetLayers)
            {
                OnActivate(character);
            }
        }

        protected abstract void OnActivate(Character target);
    }
}
