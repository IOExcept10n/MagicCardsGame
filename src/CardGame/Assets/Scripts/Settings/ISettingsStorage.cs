using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings
{
    public interface ISettingsStorage
    {
        T Load<T>(string key, T defaultValue);
        void Save<T>(string key, T value);
        bool HasKey(string key);
    }
}
