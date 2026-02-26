using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Input;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class CardHandNavigator
    {
        private readonly Hand hand;
        private readonly CardPanelController panel;
        private readonly CardInputController input;

        private int selectedIndex = -1;

        public CardHandNavigator(
            Hand hand,
            CardPanelController panel,
            CardInputController input)
        {
            this.hand = hand;
            this.panel = panel;
            this.input = input;
        }

        public void Update()
        {
            HandleNavigation();
            HandleCancel();
            HandleDiscard();
        }

        public void UpdateSelectedIndex(int index) => selectedIndex = index;

        private void HandleNavigation()
        {;
            if (hand.Count == 0)
                return;

            if (input.NextCardPressed)
            {
                int next = selectedIndex < 0 ? 0 : (selectedIndex + 1) % hand.Count;
                Select(next);
            }

            if (input.PrevCardPressed)
            {
                int prev = selectedIndex < 0
                    ? hand.Count - 1
                    : (selectedIndex - 1 + hand.Count) % hand.Count;

                Select(prev);
            }

            if (input.NumberPressed.HasValue)
            {
                int index = input.NumberPressed.Value - 1;
                Select(index);
            }
        }

        private void HandleCancel()
        {
            if (input.CancelPressed)
            {
                panel.ClearSelection();
                selectedIndex = -1;
            }
        }

        private void HandleDiscard()
        {
            if (input.DiscardHeld)
                panel.DiscardSelected();
        }

        public void Select(int index)
        {
            if (index < 0 || index >= hand.Count)
                return;

            selectedIndex = index;
            panel.SelectCard(hand[index], false);
        }

        public void Reset()
        {
            selectedIndex = -1;
        }
    }

}
