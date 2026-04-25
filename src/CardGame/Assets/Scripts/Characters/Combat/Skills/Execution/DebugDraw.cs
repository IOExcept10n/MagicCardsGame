using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    public static class DebugDraw
    {
        public static void DrawCircle(Vector3 center, float radius, int segments = 32, Color? color = null, float duration = 0f)
        {
            Color col = color ?? Color.white;

            float angleStep = 360f / segments;
            Vector3 prevPoint = center + new Vector3(radius, 0f, 0f);

            for (int i = 1; i <= segments; i++)
            {
                float angle = angleStep * i * Mathf.Deg2Rad;

                Vector3 nextPoint = center + new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f);

                Debug.DrawLine(prevPoint, nextPoint, col, duration);

                prevPoint = nextPoint;
            }
        }

        public static void DrawDebugBoxRuntime(Vector2 origin, Vector2 size)
        {
            Vector2 half = size / 2f;

            Vector2 topLeft = origin + new Vector2(-half.x, half.y);
            Vector2 topRight = origin + new Vector2(half.x, half.y);
            Vector2 bottomLeft = origin + new Vector2(-half.x, -half.y);
            Vector2 bottomRight = origin + new Vector2(half.x, -half.y);

            Debug.DrawLine(topLeft, topRight, Color.red);
            Debug.DrawLine(topRight, bottomRight, Color.red);
            Debug.DrawLine(bottomRight, bottomLeft, Color.red);
            Debug.DrawLine(bottomLeft, topLeft, Color.red);
        }
    }
}
