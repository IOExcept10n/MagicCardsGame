using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class SpawnWall : InstantSkillBase<SpawnWall>
    {
        public WallPrefab wallPrefab;
        public float spawnDistance = 2;
        public float destroyInSeconds = 10f;

        [Header("Raycast settings")]
        public LayerMask groundMask;
        public float rayLength = 0.1f; // how far below to check

        protected override void Perform(SkillContext context)
        {
            UnityEngine.Debug.Log("Executing SpawnWall skill...");
            var origin = context.Source.transform.position;

            var direction = context.Direction?.normalized ?? Vector2.right;
            var directionX = direction.x >= 0 ? 1f : -1f;

            var wallPosition = origin + new Vector3(directionX * spawnDistance, 0, 0);
            var wall = UnityEngine.Object.Instantiate(wallPrefab.gameObject, wallPosition, Quaternion.identity);

            // Run async placement using raycast
            PlaceWallOnGroundAsync(wall.transform).Forget();

            UnityEngine.Debug.Log($"Spawned wall at {wallPosition}");

            GameObject.Destroy(wall, destroyInSeconds);
        }

        private async UniTask PlaceWallOnGroundAsync(Transform wallTransform)
        {
            var collider = wallTransform.GetComponent<Collider2D>();
            if (collider == null)
            {
                UnityEngine.Debug.LogWarning("Wall prefab has no Collider2D, cannot ground it.");
                return;
            }

            // Cast straight down from the bottom of the collider
            Vector2 origin = new Vector2(collider.bounds.center.x, collider.bounds.min.y);
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 5f, groundMask); // 5f = max search distance

            if (hit.collider != null)
            {
                // Calculate how far to move so the bottom of the collider sits on the hit point
                float offset = collider.bounds.min.y - wallTransform.position.y;
                float newY = hit.point.y - offset;

                wallTransform.position = new Vector3(wallTransform.position.x, newY, wallTransform.position.z);
                UnityEngine.Debug.Log("Wall snapped to ground at " + wallTransform.position);
            }
            else
            {
                UnityEngine.Debug.LogWarning("No ground detected below wall within ray length.");
            }

            await UniTask.Yield(); // optional, just to keep async signature
        }


        private bool IsGroundedRaycast(Transform wallTransform)
        {
            // Start ray at bottom of collider bounds if available
            var collider = wallTransform.GetComponent<Collider2D>();
            if (collider == null)
                return false;

            Vector2 origin = new Vector2(collider.bounds.center.x, collider.bounds.min.y);
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayLength, groundMask);

            return hit.collider != null;
        }
    }
}
