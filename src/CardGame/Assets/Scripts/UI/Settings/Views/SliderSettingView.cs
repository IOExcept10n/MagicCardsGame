using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public class SliderSettingView : BaseSettingView
    {
        [SerializeField] private Slider slider;
        [SerializeField] private TMP_Text valueText;

        public override void Bind(ISetting setting)
        {
            base.Bind(setting);
            var range = (IRangeSetting)setting;

            slider.minValue = range.Min;
            slider.maxValue = range.Max;
            slider.value = range.Value;

            // TODO: change display

            valueText.text = ((int)(range.Value * 100)).ToString();

            slider.onValueChanged.AddListener(v =>
            {
                range.SetValue(v);
                valueText.text = ((int)(v * 100)).ToString();
            });
        }
    }
}
