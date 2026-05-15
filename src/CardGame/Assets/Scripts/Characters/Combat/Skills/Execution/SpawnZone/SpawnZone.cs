using System;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class SpawnZone : SkillBase<SpawnZone>
    {
        [SerializeField] private float radius;
        [Range(0f, 2f)] [SerializeField] private float affectAmountPercent = 0.1f;
        [SerializeField] private float zoneDuration = 2f;
        [SerializeField] private ZonePrefab zonePrefab;

        private ZonePrefab zoneReference;

        protected override bool CanExecute(SkillContext context) => context.WorldPoint is Vector2 point;

        public override void Run(SkillContext context)
        {
            var zoneCenter = (Vector2)context.WorldPoint;
            zoneReference = GameObject.Instantiate(zonePrefab, zoneCenter, Quaternion.identity);
            zoneReference.InitializeModifiers(new SpeedModifier(affectAmountPercent), new JumpModifier(affectAmountPercent));

            zoneReference.transform.localScale = Vector3.one * radius * 2f;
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
    }

    public class SpeedModifier : IMovementModifier<MovementStats>
    {
        private readonly float speedAmountPercent;
        public SpeedModifier(float percent)
        {
            speedAmountPercent = percent;
        }

        public void Apply(ref MovementStats parameters)
        {
            parameters.maxSpeed *= speedAmountPercent;
            parameters.acceleration *= speedAmountPercent;
            parameters.deceleration *= speedAmountPercent;
        }
    }

    public class JumpModifier : IMovementModifier<JumpStats>
    {
        private readonly float speedAmountPercent;
        public JumpModifier(float percent)
        {
            speedAmountPercent = percent;
        }

        public void Apply(ref JumpStats parameters)
        {
            parameters.timeToApex *= speedAmountPercent;
            parameters.jumpHeight *= speedAmountPercent;
        }
    }
}
