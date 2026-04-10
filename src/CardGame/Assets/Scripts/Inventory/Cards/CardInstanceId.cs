using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Cards
{
    public readonly struct CardInstanceId : IEquatable<CardInstanceId>
    {
        public readonly Guid Value;

        public CardInstanceId(Guid value)
        {
            Value = value;
        }

        public static CardInstanceId Create() => new(Guid.NewGuid());

        public bool Equals(CardInstanceId other) => Value == other.Value;
    }
}
