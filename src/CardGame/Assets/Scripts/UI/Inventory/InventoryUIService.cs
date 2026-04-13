using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory
{
    public class InventoryUIService
    {
        private readonly InventoryController controller;
        private readonly InventoryView view;

        public bool IsOpen { get; private set; }

        public InventoryUIService(
            InventoryController controller,
            InventoryView view)
        {
            this.controller = controller;
            this.view = view;
        }

        public void Open()
        {
            if (IsOpen) return;

            if (!ModalStateService.TryEnter(ModalState.Inventory))
                return;

            IsOpen = true;
            view.gameObject.SetActive(true);

            controller.OnOpen();
        }

        public void Close()
        {
            if (!IsOpen) return;

            if (!controller.CanClose())
                return;

            ModalStateService.Exit(ModalState.Inventory);

            controller.OnClose();

            IsOpen = false;
            view.gameObject.SetActive(false);
        }
    }
}
