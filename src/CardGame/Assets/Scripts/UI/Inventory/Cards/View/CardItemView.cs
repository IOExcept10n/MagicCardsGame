using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared.ViewModels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Cards.View
{
    public class CardItemView : MonoBehaviour
    {
        public event Action<CardInstanceId> OnClicked;

        [Header("UI")]
        [SerializeField] private Image icon;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text costText;

        [Header("States")]
        [SerializeField] private GameObject selectedFrame;

        [SerializeField] private GameObject inDeckOverlay;

        [SerializeField] private Button button;

        private CardInstanceId id;

        public void Bind(CardItemVM vm)
        {
            id = vm.Id;

            costText.text = vm.Definition.Cost.ToString();
            icon.sprite = vm.Definition.Icon;
            background.color = vm.Definition.GetCardColor();

            selectedFrame.SetActive(vm.IsSelected);
            inDeckOverlay.SetActive(vm.IsInDeck);
        }

        private void Awake()
        {
            button.onClick.AddListener(() => OnClicked?.Invoke(id));
        }
    }
}
