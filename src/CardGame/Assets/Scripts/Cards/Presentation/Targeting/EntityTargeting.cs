using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public class EntityTargeting : TargetingMode
    {
        private readonly List<ITargetable> targets = new();
        private ITargetable currentTarget;

        private Transform player;
        private CardInputController input;
        private Camera cam;

        private const float stickDeadZone = 0.25f;
        private const float minDotToConsider = 0.4f;     // ~66°
        private const float maxDistance = 15f;

        private Vector3 lastStickDir;

        public override void Enter()
        {
            player = panel.Character.transform;
            input = panel.Input;
            cam = Camera.main;

            CollectTargets();
            AutoSelectClosest();
        }

        public override void Update()
        {
            if (input.IsGamepadAim)
                UpdateGamepadSelection();
            else
                UpdateMouseSelection();

            if (input.CastPressed && currentTarget != null)
            {
                panel.PlaySelected(new Runtime.CardInputData(currentTarget.Transform.gameObject, null));
            }
        }

        public override void Exit()
        {
            ClearHighlight();
        }

        public override void TryReleaseCast()
        {
            if (castOnRelease && currentTarget != null)
            {
                panel.PlaySelected(new CardInputData(currentTarget.Transform.gameObject, null));
            }
        }

        private void CollectTargets()
        {
            targets.Clear();

            var all = GameObject.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);

            foreach (var mb in all)
            {
                if (mb is ITargetable t && t.IsAlive)
                {
                    //float dist = Vector3.Distance(player.position, t.Transform.position);
                    //if (dist <= maxDistance)
                        targets.Add(t);
                }
            }
        }

        private void UpdateMouseSelection()
        {
            Vector2 screenPos = input.Aim;

            Ray ray = cam.ScreenPointToRay(screenPos);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

            if (hit.collider != null)
            {
                var target = hit.collider.GetComponent<ITargetable>();
                SetCurrentTarget(target);
            }
            else
            {
                SetCurrentTarget(null);
            }
        }

        private void UpdateGamepadSelection()
        {
            Vector2 stick = input.Aim;

            if (stick.magnitude < stickDeadZone)
                return;

            Vector3 dir = new Vector3(stick.x, stick.y, 0f).normalized;

            ITargetable bestTarget = null;
            float bestDot = -1f;
            float bestDistance = 0f;

            foreach (var t in targets)
            {
                Vector3 toTarget = t.Transform.position - player.position;
                float distance = toTarget.magnitude;

                if (distance > maxDistance)
                    continue;

                Vector3 toDir = toTarget.normalized;
                float dot = Vector3.Dot(dir, toDir);

                if (dot < minDotToConsider)
                    continue;

                if (dot > bestDot ||
                   (Mathf.Approximately(dot, bestDot) && distance < bestDistance))
                {
                    bestDot = dot;
                    bestDistance = distance;
                    bestTarget = t;
                }
            }

            if (bestTarget == null)
                return;

            // --- Если цели нет — просто выбираем ---
            if (currentTarget == null)
            {
                SetCurrentTarget(bestTarget);
                lastStickDir = dir;
                return;
            }

            // --- Если та же цель — ничего не делаем ---
            if (bestTarget == currentTarget)
            {
                lastStickDir = dir;
                return;
            }

            // --- Проверяем, действительно ли игрок сменил направление ---
            float directionChange = Vector3.Dot(lastStickDir, dir);

            if (directionChange < 0.9f) // игрок явно повернул стик
            {
                SetCurrentTarget(bestTarget);
                lastStickDir = dir;
            }
        }

        private void SetCurrentTarget(ITargetable target)
        {
            if (currentTarget == target)
                return;

            ClearHighlight();

            currentTarget = target;

            if (currentTarget != null)
                Highlight(currentTarget);
        }

        private void Highlight(ITargetable target)
        {
            // например включить outline
            var renderer = target.Transform.GetComponentInChildren<SpriteRenderer>();
            if (renderer != null)
                renderer.color = Color.red;
        }

        private void ClearHighlight()
        {
            if (currentTarget == null)
                return;

            var renderer = currentTarget.Transform.GetComponentInChildren<SpriteRenderer>();
            if (renderer != null)
                renderer.color = Color.white;
        }

        private void AutoSelectClosest()
        {
            float bestDist = float.MaxValue;
            ITargetable best = null;

            foreach (var t in targets)
            {
                float dist = Vector3.Distance(player.position, t.Transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = t;
                }
            }

            if (best != null)
                SetCurrentTarget(best);
        }
    }
}
