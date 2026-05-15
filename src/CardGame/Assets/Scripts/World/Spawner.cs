using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using UnityEngine;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.Zones;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private SummonConfiguration summonConfig;
        [SerializeField] private float spawnRadius;
        [SerializeField] private int spawnCount = 1;
        [SerializeField] private float spawnDelay;
        [SerializeField] private Collider2D patrolZone;
        [SerializeField] private Collider2D chaseZone;

        private TickTimer tickTimer;
        private int count = 0;

        private void Awake()
        {
            tickTimer = new(spawnDelay);
            tickTimer.OnElapsed += SummonCharacter;
        }

        private void SummonCharacter()
        {
            Game.Services.GetRequiredService<CharacterFactory>().SummonEnemy(summonConfig, (Vector2)transform.position + Random.insideUnitCircle * spawnRadius, new(new ColliderZoneProvider(patrolZone), new ColliderZoneProvider(chaseZone)));
            if (++count >= spawnCount)
                tickTimer.Stop();
        }

        private void Update() => tickTimer.Tick(Time.deltaTime);
    }
}
