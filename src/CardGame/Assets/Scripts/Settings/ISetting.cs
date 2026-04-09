using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public interface ISetting<T> : ISetting
    {
        T Value { get; }

        void SetValue(T value);

        event Action<T> OnChanged;
    }

    public interface ISetting
    {
        string DisplayName { get; }
        Type ValueType { get; }
        object UntypedValue { get; }
    }
}
