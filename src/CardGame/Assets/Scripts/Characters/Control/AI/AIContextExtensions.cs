using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public static class AIContextExtensions
    {
        public static Vector2 DirectionTowardsTarget(this AIContext context)
        {
            var target = context.Vision.PriorityTarget;
            if (target == null)
                return Vector2.zero;

            Vector2 pos = context.Character.Transform.position;
            Vector2 targetPos = target.Transform.position;

            return (targetPos - pos).normalized;
        }

        public static float DistanceToTarget(this AIContext context)
        {
            var target = context.Vision.PriorityTarget;
            if (target == null)
                return float.NaN;

            Vector2 pos = context.Character.Transform.position;
            Vector2 targetPos = target.Transform.position;

            return Vector2.Distance(targetPos, pos);
        }
    }
}
