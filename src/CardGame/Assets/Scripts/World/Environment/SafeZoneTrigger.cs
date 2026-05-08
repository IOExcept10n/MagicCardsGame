using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment
{
    public class SafeZoneTrigger : MonoBehaviour
    {
        private readonly HashSet<Character> inside = new();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var character) &&
                character.TargetLayers == Core.TargetLayers.Player)
            {
                if (inside.Add(character))
                {
                    SafeZoneService.EnterZone(character);
                    Debug.Log("Player entered safe zone");
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var character) &&
                character.TargetLayers == Core.TargetLayers.Player)
            {
                if (inside.Remove(character) && !IsStillInside(character))
                {
                    SafeZoneService.ExitZone(character);
                    Debug.Log("Player exited safe zone");
                }
            }
        }

        private bool IsStillInside(Character character)
        {
            var colliders = character.GetComponents<Collider2D>();

            foreach (var col in colliders)
            {
                if (col.IsTouching(GetComponent<Collider2D>()))
                    return true;
            }

            return false;
        }
    }
}
