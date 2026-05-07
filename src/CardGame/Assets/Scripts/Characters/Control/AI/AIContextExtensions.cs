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

        public static bool IsInPatrolZone(this AIContext context)
        {
            return context.Zones?.PatrolZone != null && context.Zones.PatrolZone.IsInside(context.Character.Transform.position);
        }

        public static bool IsInChaseZone(this AIContext context)
        {
            return context.Zones?.ChaseZone != null && context.Zones.ChaseZone.IsInside(context.Character.Transform.position);
        }

        public static Vector2 DirectionToPatrolCenter(this AIContext context)
        {
            return (context.Zones.PatrolCenter - (Vector2)context.Character.Transform.position).normalized;
        }

        public static float DistanceToPatrolCenter(this AIContext context)
        {
            return Vector2.Distance(context.Character.Transform.position, context.Zones.PatrolCenter);
        }
    }
}
