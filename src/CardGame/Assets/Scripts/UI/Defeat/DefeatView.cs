using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Defeat
{
    public class DefeatView : MonoBehaviour
    {
        [SerializeField] private GameObject root;

        public void SetVisible(bool visible)
        {
            if (root != null) root.SetActive(visible);
        }
    }
}