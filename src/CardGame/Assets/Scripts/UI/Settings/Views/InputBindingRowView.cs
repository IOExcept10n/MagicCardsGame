using System;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public class InputBindingRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text actionLabel;
        [SerializeField] private TMP_Text bindingLabel;
        [SerializeField] private Button rebindButton;

        private InputBindingEntry entry;

        public InputBindingEntry Entry => entry;

        public void Bind(InputBindingEntry entry, Action onRebindClicked)
        {
            this.entry = entry;
            if (actionLabel != null) actionLabel.text = entry.DisplayLabel;
            RefreshLabel();

            if (rebindButton != null)
            {
                rebindButton.onClick.RemoveAllListeners();
                rebindButton.onClick.AddListener(() => onRebindClicked?.Invoke());
            }
        }

        public void RefreshLabel()
        {
            if (entry == null || bindingLabel == null) return;
            bindingLabel.text = entry.CurrentBinding;
        }
    }
}
