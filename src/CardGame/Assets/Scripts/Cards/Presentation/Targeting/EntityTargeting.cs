using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public class EntityTargeting : TargetingMode
    {
        private readonly List<ITargetable> targets = new();
        private ITargetable currentTarget;

        private Transform player;
        private CardInputAdapter input;
        private Camera cam;

        private const float stickDeadZone = 0.25f;
        private const float minDotToConsider = 0.4f;
        private const float maxDistance = 15f;
        private const float gamepadInputCooldown = 0.08f;

        private float lastStickSelectTime;
        private GameObject reticle;

        public override void Enter()
        {
            player = panel.Character.transform;
            input = panel.Input;
            cam = Camera.main;

            CollectTargets();
            AutoSelectClosest();

            var prefab = panel.Targeting != null ? panel.Targeting.ReticlePrefab : null;
            if (prefab != null)
            {
                reticle = Object.Instantiate(prefab);
                reticle.name = "AimReticle";
                reticle.SetActive(input != null && !input.IsGamepadAim);
            }
        }

        public override void Update()
        {
            CollectTargets();

            if (currentTarget != null && (currentTarget.Transform == null || !currentTarget.IsAlive))
            {
                ClearHighlight();
                currentTarget = null;
                AutoSelectClosest();
            }

            if (reticle != null)
                reticle.SetActive(input != null && !input.IsGamepadAim);

            if (input != null && input.IsGamepadAim)
                UpdateGamepadSelection();
            else
                UpdateMouseSelection();

            if (input != null && input.CastPressed && currentTarget != null)
                panel.PlaySelected(new CardInputData(currentTarget.Transform.gameObject, null));
        }

        public override void Exit()
        {
            ClearHighlight();
            if (reticle != null)
            {
                Object.Destroy(reticle);
                reticle = null;
            }
        }

        public override void TryReleaseCast()
        {
            if (castOnRelease && currentTarget != null)
                panel.PlaySelected(new CardInputData(currentTarget.Transform.gameObject, null));
        }

        private void CollectTargets()
        {
            targets.Clear();
            var all = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            foreach (var mb in all)
                if (mb is ITargetable t && t.IsAlive)
                    targets.Add(t);
        }

        private void UpdateMouseSelection()
        {
            if (cam == null) return;

            float radius = panel.Targeting != null ? panel.Targeting.AimAssistRadius : 1.5f;
            float smoothness = panel.Targeting != null ? panel.Targeting.AimAssistSmoothness : 0.5f;
            float pickRadius = panel.Targeting != null ? panel.Targeting.ReticlePickRadius : 0.4f;

            Vector2 screenPos = input != null ? input.Aim : Mouse.current.position.ReadValue();
            Vector3 mouseWorld = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
            mouseWorld.z = player != null ? player.position.z : 0f;

            Vector3 reticlePos = AimAssist.ComputeReticle(mouseWorld, targets, radius, smoothness, out _);
            if (reticle != null) reticle.transform.position = reticlePos;

            ITargetable chosen = null;
            var hits = Physics2D.OverlapCircleAll(reticlePos, pickRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                var hit = hits[i];
                if (hit == null) continue;
                var targetable = hit.GetComponentInParent<ITargetable>();
                if (targetable != null && targetable.IsAlive)
                {
                    chosen = targetable;
                    break;
                }
            }

            SetCurrentTarget(chosen);
        }

        private void UpdateGamepadSelection()
        {
            Vector2 stick = input != null ? input.Aim : Vector2.zero;
            if (stick.magnitude < stickDeadZone) return;

            Vector3 origin = currentTarget != null ? currentTarget.Transform.position : (player != null ? player.position : Vector3.zero);
            ITargetable best = AimAssist.PickDirectional(origin, stick, targets, maxDistance, minDotToConsider, currentTarget);
            if (best == null) return;

            if (Time.unscaledTime - lastStickSelectTime < gamepadInputCooldown) return;
            SetCurrentTarget(best);
            lastStickSelectTime = Time.unscaledTime;
        }

        private void SetCurrentTarget(ITargetable target)
        {
            if (currentTarget == target) return;

            ClearHighlight();
            currentTarget = target;
            if (currentTarget != null) Highlight(currentTarget);
        }

        private void Highlight(ITargetable target)
        {
            var renderer = target.Transform.GetComponentInChildren<SpriteRenderer>();
            if (renderer != null) renderer.color = Color.red;
        }

        private void ClearHighlight()
        {
            if (currentTarget == null) return;
            if (currentTarget.Transform == null) return;
            var renderer = currentTarget.Transform.GetComponentInChildren<SpriteRenderer>();
            if (renderer != null) renderer.color = Color.white;
        }

        private void AutoSelectClosest()
        {
            float bestDist = float.MaxValue;
            ITargetable best = null;
            if (player == null) return;

            foreach (var t in targets)
            {
                if (t == null || !t.IsAlive || t.Transform == null) continue;
                float dist = Vector3.Distance(player.position, t.Transform.position);
                if (dist < bestDist) { bestDist = dist; best = t; }
            }

            if (best != null) SetCurrentTarget(best);
        }
    }
}
