namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Capabilities
{
    public interface IRangeSetting : ISetting<float>
    {
        float Min { get; }
        float Max { get; }
    }
}
