using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Pause
{

    public class PauseView : MonoBehaviour
    {
        [SerializeField] private GameObject root;

        public void Show()
        {
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
        }
    }
}
