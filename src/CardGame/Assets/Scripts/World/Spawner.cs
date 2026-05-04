using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using UnityEngine;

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
            CharacterFactory.SummonEnemy(summonConfig, (Vector2)transform.position + Random.insideUnitCircle * spawnRadius, new(patrolZone, chaseZone));
            if (++count >= spawnCount)
                tickTimer.Stop();
        }

        private void Update() => tickTimer.Tick(Time.deltaTime);
    }
}
