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

        public override bool Equals(object obj) => obj is CardInstanceId id && Equals(id);

        public override int GetHashCode()
        {
            return HashCode.Combine(Value);
        }

        public static bool operator ==(CardInstanceId left, CardInstanceId right) => left.Equals(right);
        public static bool operator !=(CardInstanceId left, CardInstanceId right) => !(left == right);
    }
}
