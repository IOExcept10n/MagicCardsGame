using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Drops
{
    [RequireComponent(typeof(Collider2D))]
    public class SpiritHomingSensor : MonoBehaviour
    {
        [SerializeField] private Spirit spirit;

        private void Reset()
        {
            spirit = GetComponentInParent<Spirit>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (spirit == null || spirit.Collected) return;
            if (!other.TryGetComponent<Character>(out var c)) return;
            if (c.TargetLayers != TargetLayers.Player) return;
            spirit.SetHomingTarget(c.transform);
        }
    }
}
