using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class SafeZoneTrigger : MonoBehaviour
    {
        private readonly HashSet<Character> inside = new();
        private Collider2D checkCollider;

        private void Awake()
        {
            checkCollider = GetComponent<Collider2D>();
        }


        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<Character>(out var character) &&
                character.TargetLayers == Core.TargetLayers.Player)
            {
                //Debug.Log("Player is trying to enter safe zone");
                if (inside.Add(character) && IsStillInside(character))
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
                //Debug.Log("Player is trying to exit safe zone");
                if (!IsStillInside(character) && inside.Remove(character))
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
                if (col.IsTouching(checkCollider))
                    return true;
            }

            return false;
        }
    }
}
