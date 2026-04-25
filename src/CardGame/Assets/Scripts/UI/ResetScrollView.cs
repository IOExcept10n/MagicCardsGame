using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI
{
    public class ResetScrollView : MonoBehaviour
    {
        public ScrollRect scrollRect;

        private void OnEnable()
        {
            ResetToTop();
        }

        public void ResetToTop()
        {
            if (scrollRect != null && scrollRect.content != null)
            {
                scrollRect.content.anchoredPosition = Vector2.zero;

                if (scrollRect.verticalScrollbar != null)
                    scrollRect.verticalScrollbar.value = 1f;
            }
        }
    }

}
