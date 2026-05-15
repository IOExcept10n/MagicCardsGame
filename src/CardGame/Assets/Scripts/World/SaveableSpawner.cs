using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.Zones;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    public class SaveableSpawner : SaveableBehaviour
    {
        [SerializeField] private SummonConfiguration bossConfig;
        [SerializeField] private Vector3 spawnOffset;
        [SerializeField] private Collider2D patrolZone;
        [SerializeField] private Collider2D chaseZone;
        [SerializeField] private List<SaveableCollectibleItem> deferredDrops = new();

        private bool killed;
        private bool spawnAttempted;
        private LifecycleComponent boundLifecycle;

        public override ObjectState CaptureState() => new()
        {
            isOpened = killed,
        };

        public override void RestoreState(ObjectState state)
        {
            killed = state != null && state.isOpened;
        }

        private void Start()
        {
            if (spawnAttempted || killed) return;
            SpawnBoss();
        }

        private void OnDestroy()
        {
            if (boundLifecycle != null) boundLifecycle.OnDeath -= OnBossDeath;
        }

        private void SpawnBoss()
        {
            spawnAttempted = true;

            var zones = new AIZones(new ColliderZoneProvider(patrolZone), new ColliderZoneProvider(chaseZone));
            var enemy = Game.Services.GetRequiredService<CharacterFactory>().SummonEnemy(bossConfig, transform.position + spawnOffset, zones);
            if (enemy == null) return;

            boundLifecycle = enemy.Get<LifecycleComponent>();
            if (boundLifecycle != null) boundLifecycle.OnDeath += OnBossDeath;
        }

        private void OnBossDeath()
        {
            killed = true;
            foreach (var drop in deferredDrops)
            {
                if (drop != null) drop.Release();
            }
        }
    }
}
