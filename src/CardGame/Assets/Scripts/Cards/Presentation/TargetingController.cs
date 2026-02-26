using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class TargetingController : MonoBehaviour
    {
        private TargetingMode currentMode;

        [SerializeField] private GameObject worldCursorPrefab;

        public GameObject WorldCursorPrefab => worldCursorPrefab;

        public void StartTargeting(CardInstance card, CardPanelController panel, bool castOnRelease = false)
        {
            StopTargeting();

            currentMode = CreateMode(card.Definition.TargetingType);
            currentMode.Initialize(card, panel, castOnRelease);
            currentMode.Enter();
        }

        public void StopTargeting()
        {
            if (currentMode == null) return;

            currentMode.Exit();
            currentMode = null;
        }

        public void ReleaseCast()
        {
            currentMode.TryReleaseCast();
        }

        private TargetingMode CreateMode(CardTargeting type)
        {
            return type switch
            {
                CardTargeting.Instant => new InstantTargeting(),
                CardTargeting.Directional => new DirectionalTargeting(),
                CardTargeting.Point => new PointTargeting(),
                CardTargeting.Entity => new EntityTargeting(),
                _ => null
            };
        }

        private void Update()
        {
            currentMode?.Update();
        }
    }
}
