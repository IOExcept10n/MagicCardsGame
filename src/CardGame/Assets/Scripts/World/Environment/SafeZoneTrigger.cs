using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment
{
    public class SafeZoneTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var character) && character.TargetLayers == Core.TargetLayers.Player)
            {
                SafeZoneService.EnterZone(character);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var character) && character.TargetLayers == Core.TargetLayers.Player)
            {
                SafeZoneService.ExitZone(character);
            }
        }
    }
}
