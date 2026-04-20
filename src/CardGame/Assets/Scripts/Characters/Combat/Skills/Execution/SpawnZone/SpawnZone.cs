using MIDIFrogs.CardGame.Assets.Scripts.Core;
using System;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class SpawnZone : SkillBase<SpawnZone>
    {
        [SerializeField] private float radius;
        [Range(0f, 1f)] [SerializeField] private float affectAmountPercent = 0.1f;
        [SerializeField] private float zoneDuration = 2f;
        [SerializeField] private ZonePrefab slowZonePrefab;
        [SerializeField] private ZonePrefab speedZonePrefab;
        [SerializeField] private ZoneType zoneType;

        private ZonePrefab zoneReference;

        protected override bool CanExecute(SkillContext context) => context.WorldPoint is Vector2 point;

        public override void Run(SkillContext context)
        {
            var zoneCenter = (Vector2)context.WorldPoint;
            if (zoneType == ZoneType.Speed)
            {
                zoneReference = GameObject.Instantiate(speedZonePrefab, zoneCenter, Quaternion.identity);
                zoneReference.InitializeModifier(new SpeedModifier(affectAmountPercent));
            }
            else
            {
                zoneReference = GameObject.Instantiate(slowZonePrefab, zoneCenter, Quaternion.identity);
                zoneReference.InitializeModifier(new SlowModifier(affectAmountPercent));
            }

            zoneReference.transform.localScale = Vector3.one * radius * 2f; // Assuming the prefab has a default size of 1 unit diameter.

            
        }

        public override void Tick(float deltaTime)
        {
            zoneDuration -= deltaTime;

            if (zoneDuration <= 0)
            {
                GameObject.Destroy(zoneReference.gameObject);
                Interrupt();
            }
        }

        private enum ZoneType
        {
            Slow,
            Speed
        }

        private class SlowModifier : IMovementModifier<MovementStats>
        {
            private readonly float slowAmountPercent;
            public SlowModifier(float percent)
            {
                slowAmountPercent = percent;
            }

            public void Apply(ref MovementStats parameters)
            {
                parameters.maxSpeed -= parameters.maxSpeed * slowAmountPercent;
                parameters.acceleration -= parameters.acceleration * slowAmountPercent;
                parameters.deceleration -= parameters.deceleration * slowAmountPercent;
            }
        }

        private class SpeedModifier : IMovementModifier<MovementStats>
        {
            private readonly float speedAmountPercent;
            public SpeedModifier(float percent)
            {
                speedAmountPercent = percent;
            }

            public void Apply(ref MovementStats parameters)
            {
                parameters.maxSpeed += parameters.maxSpeed * speedAmountPercent;
                parameters.acceleration += parameters.acceleration * speedAmountPercent;
                parameters.deceleration += parameters.deceleration * speedAmountPercent;
            }
        }
    }
}
