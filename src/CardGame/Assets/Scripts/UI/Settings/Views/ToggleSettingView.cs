using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public class ToggleSettingView : BaseSettingView
    {
        [SerializeField] private Toggle toggle;

        public override void Bind(ISetting setting)
        {
            base.Bind(setting);
            var s = (ISetting<bool>)setting;

            toggle.isOn = s.Value;

            toggle.onValueChanged.AddListener(v =>
            {
                s.SetValue(v);
            });

            s.OnChanged += v =>
            {
                toggle.SetIsOnWithoutNotify(v);
            };
        }
    }
}
