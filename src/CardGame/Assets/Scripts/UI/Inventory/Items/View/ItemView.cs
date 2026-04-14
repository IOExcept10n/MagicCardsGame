using System;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Items.View
{
    public class ItemView : MonoBehaviour
    {
        public event Action<string> OnClicked;

        [SerializeField] private Image icon;
        [SerializeField] private GameObject selectedFrame;
        [SerializeField] private TMP_Text countText;
        [SerializeField] private Button button;

        private string itemId;

        public void Bind(ItemVM vm)
        {
            itemId = vm.ItemId;

            selectedFrame.SetActive(vm.IsSelected);
            countText.text = vm.Count.ToString();
            icon.sprite = vm.Icon;
        }

        private void Awake()
        {
            button.onClick.AddListener(() => OnClicked?.Invoke(itemId));
        }
    }
}
