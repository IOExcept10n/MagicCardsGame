using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public class Setting<T> : ISetting<T>
    {
        private T _value;
        private readonly string _key;
        private readonly ISettingsStorage _storage;

        public event Action<T> OnChanged;

        public T Value => _value;

        public Type ValueType => typeof(T);
        public object UntypedValue => _value;

        public string DisplayName { get; }

        public Setting(
            string key,
            string displayName,
            T defaultValue,
            ISettingsStorage storage)
        {
            _key = key;
            _storage = storage;
            DisplayName = displayName;

            _value = _storage.Load(key, defaultValue);
        }

        public void SetValue(T value)
        {
            if (Equals(_value, value))
                return;

            _value = value;

            _storage.Save(_key, value);
            OnChanged?.Invoke(_value);
        }
    }
}
