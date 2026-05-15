using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview.View
{
    public class ItemPreviewView : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;

        [Header("Localization")]
        [SerializeField] private string emptyTitle = string.Empty;
        [SerializeField] private string emptyDescription = "Select a card to see its information";
        [SerializeField] private Sprite emptyImage;

        public void Show(ItemVM vm)
        {
            gameObject.SetActive(true);
            nameText.text = vm.Name;
            descriptionText.text = vm.Description;
            icon.color = Color.white;
            icon.sprite = vm.Icon;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void Clear()
        {
            nameText.text = emptyTitle;
            descriptionText.text = emptyDescription;
            if (emptyImage == null)
            {
                icon.color = default;
            }
            else
            {
                icon.color = Color.white;
                icon.sprite = emptyImage;
            }
        }
    }
}
