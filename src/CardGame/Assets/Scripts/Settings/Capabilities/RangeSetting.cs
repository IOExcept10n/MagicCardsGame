namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities
{
    public class RangeSetting : Setting<float>, IRangeSetting
    {
        public float Min { get; }
        public float Max { get; }

        public RangeSetting(
            string key,
            string displayName,
            float defaultValue,
            float min,
            float max,
            ISettingsStorage storage)
            : base(key, displayName, defaultValue, storage)
        {
            Min = min;
            Max = max;
        }
    }
}
