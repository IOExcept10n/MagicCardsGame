using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings
{
    public class SettingsSectionView : MonoBehaviour
    {
        [SerializeField] private Transform container;

        public void Build(SettingsSection section, SettingViewFactory factory)
        {
            foreach (var setting in section.Settings)
            {
                var view = factory.Create(setting, container);
                view.Bind(setting);
            }
        }
    }
}
