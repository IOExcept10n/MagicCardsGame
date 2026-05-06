using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    /// <summary>
    /// Manages card targeting modes and interactions.
    /// </summary>
    public class TargetingController : MonoBehaviour
    {
        private TargetingMode currentMode;

        [SerializeField] private GameObject worldCursorPrefab;
        [SerializeField] private Material lineMaterial;

        /// <summary>
        /// Prefab used to display a cursor in the world for targeting.
        /// </summary>
        public GameObject WorldCursorPrefab => worldCursorPrefab;

        /// <summary>
        /// A material to draw line with.
        /// </summary>
        public Material LineMaterial => lineMaterial;

        /// <summary>
        /// Starts targeting for the specified card.
        /// <br/>
        /// Stops any previous targeting mode before starting a new one.
        /// </summary>
        /// <param name="card">Card instance to target with.</param>
        /// <param name="panel">Panel controller managing the card UI.</param>
        /// <param name="castOnRelease">Whether to release the cast on input release.</param>
        public void StartTargeting(CardInstance card, CardPanelController panel, bool castOnRelease = false)
        {
            StopTargeting();

            currentMode = CreateMode(card.Definition.TargetingType);
            currentMode.Initialize(card, panel, castOnRelease);
            currentMode.Enter();
        }

        /// <summary>
        /// Stops the current targeting mode, if any.
        /// </summary>
        public void StopTargeting()
        {
            if (currentMode == null) return;

            currentMode.Exit();
            currentMode = null;
        }

        /// <summary>
        /// Attempts to release the cast of the current card being targeted.
        /// </summary>
        public void ReleaseCast()
        {
            currentMode?.TryReleaseCast();
        }

        /// <summary>
        /// Creates a <see cref="TargetingMode"/> instance corresponding to a <see cref="CardTargeting"/> type.
        /// </summary>
        /// <param name="type">Targeting type of the card.</param>
        /// <returns>New targeting mode or null for unsupported types.</returns>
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

        /// <summary>
        /// Updates the active targeting mode every frame.
        /// </summary>
        private void Update()
        {
            currentMode?.Update();
        }
    }
}
