using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects.Doors;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Triggers
{
    public class DoorCloseTrigger : TriggerBase
    {
        [SerializeField] private DoorBase door;
        [SerializeField] private bool animate = true;

        protected override void OnCharacterEntered(Character character)
        {
            if (door == null) return;
            door.Close(animate);
        }
    }
}
