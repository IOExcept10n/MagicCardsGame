using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Input;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Handles input-based navigation and selection of cards in a hand.
    /// </summary>
    public class CardHandNavigator
    {
        private readonly Hand hand;
        private readonly CardPanelController panel;
        private readonly CardInputAdapter input;

        private int selectedIndex = -1;

        /// <summary>
        /// Initializes the navigator with the target hand, panel controller, and input controller.
        /// </summary>
        /// <param name="hand">Hand to navigate.</param>
        /// <param name="panel">Card panel controller managing visuals.</param>
        /// <param name="input">Input controller providing navigation signals.</param>
        public CardHandNavigator(
            Hand hand,
            CardPanelController panel,
            CardInputAdapter input)
        {
            this.hand = hand;
            this.panel = panel;
            this.input = input;
        }

        /// <summary>
        /// Updates navigation and input handling.
        /// <br/>
        /// Should be called every frame.
        /// </summary>
        public void Update()
        {
            HandleNavigation();
            HandleCancel();
            HandleDiscard();
        }

        /// <summary>
        /// Updates the internal selected index.
        /// </summary>
        /// <param name="index">New index to set as selected.</param>
        public void UpdateSelectedIndex(int index) => selectedIndex = index;

        /// <summary>
        /// Handles navigation input (next, previous, or number key) and selects cards accordingly.
        /// </summary>
        private void HandleNavigation()
        {
            if (hand.Count == 0)
                return;

            if (input.NextCardPressed)
            {
                int next = selectedIndex < 0
                    ? 0
                    : selectedIndex + 1;

                Select(next);
            }

            if (input.PrevCardPressed)
            {
                int prev = selectedIndex < 0
                    ? hand.Count - 1
                    : selectedIndex - 1;

                SelectBackward(prev);
            }

            if (input.NumberPressed.HasValue)
            {
                int index = input.NumberPressed.Value - 1;
                Select(index);
            }
        }

        private void SelectBackward(int startIndex)
        {
            if (hand.Count == 0)
                return;

            int current = startIndex;

            for (int i = 0; i < hand.Count; i++)
            {
                if (current < 0)
                    current = hand.Count - 1;

                if (panel.IsCardSelectable(hand[current]))
                {
                    selectedIndex = current;
                    panel.SelectCard(hand[current], false);
                    return;
                }

                current--;
            }
        }

        /// <summary>
        /// Handles cancel input, clearing selection and resetting index.
        /// </summary>
        private void HandleCancel()
        {
            if (input.CancelPressed)
            {
                panel.ClearSelection();
                selectedIndex = -1;
            }
        }

        /// <summary>
        /// Handles discard input, discarding the currently selected card if input is held.
        /// </summary>
        private void HandleDiscard()
        {
            if (input.DiscardHeld)
                panel.DiscardSelected();
        }

        /// <summary>
        /// Selects a card at the given index, updating the panel and internal state.
        /// </summary>
        /// <param name="index">Index of the card to select.</param>
        public void Select(int index)
        {
            int validIndex = FindNextSelectable(index);

            if (validIndex < 0)
                return;

            selectedIndex = validIndex;
            panel.SelectCard(hand[validIndex], false);
        }

        private int FindNextSelectable(int startIndex)
        {
            if (hand.Count == 0)
                return -1;

            int current = startIndex;

            for (int i = 0; i < hand.Count; i++)
            {
                current = (current + hand.Count) % hand.Count;

                if (panel.IsCardSelectable(hand[current]))
                    return current;

                current++;
            }

            return -1;
        }

        /// <summary>
        /// Resets selection to no card selected.
        /// </summary>
        public void Reset()
        {
            selectedIndex = -1;
        }
    }
}
