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

        [Header("Entity targeting (mouse aim assist)")]
        [SerializeField] private GameObject reticlePrefab;
        [Min(0f)][SerializeField] private float aimAssistRadius = 1.5f;
        [Range(0f, 1f)][SerializeField] private float aimAssistSmoothness = 0.5f;
        [Min(0f)][SerializeField] private float reticlePickRadius = 0.4f;

        /// <summary>
        /// Prefab used to display a cursor in the world for targeting.
        /// </summary>
        public GameObject WorldCursorPrefab => worldCursorPrefab;

        /// <summary>
        /// A material to draw line with.
        /// </summary>
        public Material LineMaterial => lineMaterial;

        /// <summary>
        /// Optional reticle shown in mouse mode for entity targeting.
        /// </summary>
        public GameObject ReticlePrefab => reticlePrefab;

        /// <summary>
        /// Distance within which the reticle softly snaps to the nearest enemy.
        /// </summary>
        public float AimAssistRadius => aimAssistRadius;

        /// <summary>
        /// Strength of the soft pull toward an enemy when within radius (0..1).
        /// </summary>
        public float AimAssistSmoothness => aimAssistSmoothness;

        /// <summary>
        /// Radius used by the overlap-circle pick at the reticle position.
        /// </summary>
        public float ReticlePickRadius => reticlePickRadius;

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
            if (currentMode != null && currentMode.CanProcessTargeting()) currentMode.Update();
        }
    }
}
