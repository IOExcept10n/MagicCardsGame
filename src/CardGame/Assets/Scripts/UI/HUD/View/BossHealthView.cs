using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    internal class BossHealthView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private HealthView healthView;

        public void Bind(HealthModel model)
        {
            healthView.Bind(model);
        }

        public void Show() => root.SetActive(true);
        public void Hide() => root.SetActive(false);
    }
}
