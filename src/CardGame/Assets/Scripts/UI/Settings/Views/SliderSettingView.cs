using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public class SliderSettingView : BaseSettingView
    {
        [SerializeField] private Slider slider;

        public override void Bind(ISetting setting)
        {
            base.Bind(setting);
            var range = (IRangeSetting)setting;

            slider.minValue = range.Min;
            slider.maxValue = range.Max;
            slider.value = range.Value;

            slider.onValueChanged.AddListener(v =>
            {
                range.SetValue(v);
            });

            range.OnChanged += v =>
            {
                slider.SetValueWithoutNotify(v);
            };
        }
    }
}
