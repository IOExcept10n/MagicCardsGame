using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    public class CardInstance
    {
        private bool isBlocked;

        public CardDefinition Definition { get; set; }
        public int RuntimeCost { get; set; }
        public bool IsBlocked
        {
            get => isBlocked;
            set
            {
                if (isBlocked != value)
                {
                    isBlocked = value;
                    BlockStateChanged?.Invoke(this);
                }
            }
        }

        public event Action<CardInstance> BlockStateChanged;

        public CardInstance(CardDefinition definition)
        {
            Definition = definition;
            RuntimeCost = definition.Cost;
        }
    }
}
