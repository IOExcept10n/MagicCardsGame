using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities
{
    public class ResolutionSetting : Setting<int>, IOptionsSetting<int>
    {
        private readonly List<Resolution> resolutions;

        public ResolutionSetting(string key, string displayName, ISettingsStorage storage)
            : base(key, displayName, 0, storage)
        {
            resolutions = new(Screen.resolutions.OrderByDescending(x => x.width * x.height * (x.refreshRateRatio.numerator / (float)x.refreshRateRatio.denominator)));
        }

        public IReadOnlyList<int> Options => resolutions.Select((x, i) => i).ToList();

        public string GetDisplayName(int value)
        {
            return $"{resolutions[value].width}x{resolutions[value].height} @ {resolutions[value].refreshRateRatio.value:0.00}Hz";
        }

        string IOptionsSetting.GetDisplayName(int index) => GetDisplayName(index);

        public void SetValueFromIndex(int index) => SetValue(index);

        public bool TryGetCurrentResolution(out Resolution resolution)
        {
            if (resolutions.Count == 0)
            {
                resolution = default;
                return false;
            }
            int index = Value;
            if (index < 0 || index >= resolutions.Count) index = 0;
            resolution = resolutions[index];
            return true;
        }
    }
}
