using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public static class AimAssist
    {
        public static Vector3 ComputeReticle(
            Vector3 mouseWorld,
            IReadOnlyList<ITargetable> targets,
            float radius,
            float smoothness,
            out ITargetable nearest)
        {
            nearest = null;
            if (targets == null || radius <= 0f) return mouseWorld;

            float bestDist = radius;
            for (int i = 0; i < targets.Count; i++)
            {
                var t = targets[i];
                if (t == null || !t.IsAlive || t.Transform == null) continue;
                float d = Vector2.Distance(mouseWorld, t.Transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    nearest = t;
                }
            }

            if (nearest == null) return mouseWorld;

            float weight = Mathf.Clamp01(1f - bestDist / radius);
            float pull = Mathf.Clamp01(smoothness) * weight;
            return Vector3.Lerp(mouseWorld, nearest.Transform.position, pull);
        }

        public static ITargetable PickDirectional(
            Vector3 origin,
            Vector2 stickDir,
            IReadOnlyList<ITargetable> targets,
            float maxDistance,
            float minDot,
            ITargetable exclude)
        {
            ITargetable best = null;
            float bestScore = float.NegativeInfinity;

            if (targets == null || stickDir.sqrMagnitude < 1e-6f) return null;

            Vector3 dir = ((Vector3)stickDir).normalized;

            for (int i = 0; i < targets.Count; i++)
            {
                var t = targets[i];
                if (t == null || !t.IsAlive || t.Transform == null) continue;
                if (ReferenceEquals(t, exclude)) continue;

                Vector3 toTarget = t.Transform.position - origin;
                float distance = toTarget.magnitude;
                if (distance < 0.001f || distance > maxDistance) continue;

                float dot = Vector3.Dot(dir, toTarget / distance);
                if (dot < minDot) continue;

                float score = dot - 0.25f * (distance / maxDistance);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = t;
                }
            }

            return best;
        }
    }
}
