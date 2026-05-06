using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class SpawnWall : InstantSkillBase<SpawnWall>
    {
        public WallPrefab wallPrefab;
        public float spawnDistance;

        protected override void Perform(SkillContext context)
        {
            UnityEngine.Debug.Log("Executing SpawnWall skill...");
            var origin = context.Source.transform.position;

            var direction = context.Direction?.normalized ?? Vector2.right;
            var directionX = direction.x >= 0 ? 1f : -1f;

            var wallPosition = origin + (Vector3)direction * spawnDistance;
            UnityEngine.Object.Instantiate(wallPrefab.gameObject, wallPosition, Quaternion.identity);
            UnityEngine.Debug.Log($"Spawned wall at {wallPosition}");
        }
    }
}
