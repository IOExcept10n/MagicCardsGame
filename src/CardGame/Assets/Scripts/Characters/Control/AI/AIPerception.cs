using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    [Serializable]
    public class AIPerception
    {
        public void Update(AIContext context, float deltaTime)
        {
            var visibleTargets = context.Vision.VisibleTargets;
            visibleTargets.Clear();
            foreach (var target in context.CharacterContext.UnitRegistry.WorldTargetsRegistry)
            {
                if (IsInVision(context, target) && IsLineOfSightClear(context, target))
                    visibleTargets.Add(target);
            }

            SortTargetsByPriority(context, visibleTargets);
        }

        protected virtual bool IsInVision(AIContext context, ITargetable target)
        {
            // Checking character is invisible for himself
            if (context.Character as ITargetable == target)
                return false;

            if ((target.TargetLayers & context.VisionParams.VisibleLayers) != target.TargetLayers)
                return false;

            Vector3 dirToTarget = target.Transform.position - GetOrigin(context);
            if (dirToTarget.sqrMagnitude > context.VisionParams.VisionRadius * context.VisionParams.VisionRadius)
                return false;

            float angle = Vector3.Angle(GetForward(context), dirToTarget);
            return angle <= context.VisionParams.VisionAngle * 0.5f;
        }

        protected virtual bool IsLineOfSightClear(AIContext context, ITargetable target)
        {
            // Здесь можно добавить Raycast2D/3D для проверки препятствий
            return true;
        }

        protected virtual Vector3 GetOrigin(AIContext context) => context.Character.Transform.position;
        protected virtual Vector3 GetForward(AIContext context) => context.Vision.LookDirection;

        protected virtual void SortTargetsByPriority(AIContext context, List<ITargetable> targets)
        {
            // Базовая сортировка: ближайшая цель первая
            targets.Sort((a, b) =>
                Vector3.Distance(GetOrigin(context), a.Transform.position)
                .CompareTo(Vector3.Distance(GetOrigin(context), b.Transform.position))
            );
        }
    }
}
