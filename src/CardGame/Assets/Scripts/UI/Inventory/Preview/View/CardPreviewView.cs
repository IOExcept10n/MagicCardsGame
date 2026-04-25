using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Preview.View
{
    public class CardPreviewView : MonoBehaviour
    {
        public event Action OnToggleClicked;

        [Header("UI")]
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text costText;

        [Header("Deck Toggle")]
        [SerializeField] private Button toggleButton;
        [SerializeField] private TMP_Text toggleText;

        [Header("Localization")]
        [SerializeField] private string addText = "Add to deck";
        [SerializeField] private string removeText = "Remove from deck";
        [SerializeField] private string emptyTitle = string.Empty;
        [SerializeField] private string emptyDescription = "Select a card to see its information";
        [SerializeField] private Sprite emptyImage;

        public void Render(CardDefinition def)
        {
            gameObject.SetActive(true);
            nameText.text = def.Title;
            descriptionText.text = def.Description;
            costText.text = def.Cost.ToString();
            icon.color = Color.white;
            icon.sprite = def.Icon;
            toggleButton.gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void Clear()
        {
            nameText.text = emptyTitle;
            descriptionText.text = emptyDescription;
            costText.text = string.Empty;
            if (emptyImage == null)
            {
                icon.color = default;
            }
            else
            {
                icon.color = Color.white;
                icon.sprite = emptyImage;
            }
            toggleButton.gameObject.SetActive(false);
        }

        public void SetToggleState(bool inDeck)
        {
            toggleText.text = inDeck ? removeText : addText;
        }

        private void Awake()
        {
            toggleButton.onClick.AddListener(() => OnToggleClicked?.Invoke());
        }
    }
}
