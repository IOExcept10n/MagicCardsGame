using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects.Doors
{
    public class EnemyClearDoor : DoorBase
    {
        [SerializeField] private EnemyArea area;

        public override bool CanInteract(Character player) => !isOpened;

        public override string GetPrompt()
        {
            if (isOpened) return null;
            return area != null && !area.IsClear ? "В области ещё есть враги." : "Нажмите {0}, чтобы открыть.";
        }

        public override void Interact(Character player)
        {
            if (isOpened) return;
            if (area != null && !area.IsClear) return;

            ApplyOpen(animate: true);
        }
    }
}
