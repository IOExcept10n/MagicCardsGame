using System.Collections.Generic;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities
{
    public interface IOptionsSetting : ISetting
    {
        IReadOnlyList<object> Options { get; }

        void SetValueFromIndex(int index);

        string GetDisplayName(int index);
    }

    public interface IOptionsSetting<T> : IOptionsSetting, ISetting<T>
    {
        new IReadOnlyList<T> Options { get; }

        IReadOnlyList<object> IOptionsSetting.Options => Options.Cast<object>().ToList();

        string GetDisplayName(T value);

        string IOptionsSetting.GetDisplayName(int index) => GetDisplayName(Options[index]);
    }
}
