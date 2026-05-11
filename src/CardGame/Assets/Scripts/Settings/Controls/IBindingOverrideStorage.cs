namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls
{
    public interface IBindingOverrideStorage
    {
        string LoadOverridesJson();
        void SaveOverridesJson(string json);
    }
}
