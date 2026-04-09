using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;
using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public class DropdownSettingView : BaseSettingView
    {
        [SerializeField] private TMP_Dropdown dropdown;

        public override void Bind(ISetting setting)
        {
            base.Bind(setting);
            var options = (IOptionsSetting)setting;

            dropdown.ClearOptions();

            var display = options.Options
                .Select((o, i) => options.GetDisplayName(i))
                .ToList();

            dropdown.AddOptions(display);

            dropdown.onValueChanged.AddListener(index =>
            {
                options.SetValueFromIndex(index);
            });
        }
    }
}
