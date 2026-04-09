using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings
{
    public class SettingViewFactory : MonoBehaviour
    {
        [SerializeField] private SliderSettingView sliderPrefab;
        [SerializeField] private ToggleSettingView togglePrefab;
        [SerializeField] private DropdownSettingView dropdownPrefab;

        public BaseSettingView Create(ISetting setting, Transform parent)
        {
            if (setting is IRangeSetting)
                return Instantiate(sliderPrefab, parent);

            if (setting is IOptionsSetting)
                return Instantiate(dropdownPrefab, parent);

            if (setting.ValueType == typeof(bool))
                return Instantiate(togglePrefab, parent);

            Debug.LogWarning($"No view for setting type {setting.ValueType}");
            return null;
        }
    }
}
