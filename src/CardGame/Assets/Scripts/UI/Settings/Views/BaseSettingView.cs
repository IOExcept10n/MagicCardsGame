using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views
{
    public abstract class BaseSettingView : MonoBehaviour
    {
        [SerializeField] protected TMP_Text label;

        public virtual void Bind(ISetting setting)
        {
            label.text = setting.DisplayName;
        }
    }
}
