using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.Zones;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Beedom.Skills
{
    [Serializable]
    public class BeedomSpawnSkill : InstantSkillBase<BeedomSpawnSkill>
    {
        [SerializeField] private SummonConfiguration beeSummon;

        [Header("Spawn")]
        [SerializeField] private float spawnOffset = 0.5f;

        [Header("Zones (size of area around spawn point)")]
        [SerializeField] private Vector2 patrolZoneSize = new Vector2(3f, 3f);
        [SerializeField] private Vector2 chaseZoneSize = new Vector2(6f, 6f);

        protected override void Perform(SkillContext context)
        {
            if (beeSummon == null)
                return;

            var source = context.Source;

            Vector2 direction = context.Direction.GetValueOrDefault(Vector2.right).normalized;

            Vector2 spawnPosition =
                (Vector2)source.Transform.position + direction * spawnOffset;

            var patrolZone = new StaticZoneProvider(spawnPosition, patrolZoneSize);
            var chaseZone = new StaticZoneProvider(spawnPosition, chaseZoneSize);

            var bee = Game.Services.GetRequiredService<CharacterFactory>().SummonEnemy(
                beeSummon,
                spawnPosition,
                new AIZones(patrolZone, chaseZone)
            );

            if (bee.Movement != null)
            {
                bee.Movement.Move(direction);
            }
        }
    }
}
