using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.Zones
{
    public class FollowZoneProvider : IZoneProvider
    {
        private readonly Transform target;
        private readonly Vector2 size;
        private readonly Vector2 offset;

        public FollowZoneProvider(Transform target, Vector2 size, Vector2 offset = default)
        {
            this.target = target;
            this.size = size;
            this.offset = offset;
        }

        public Vector2 GetCenter()
        {
            return (Vector2)target.position + offset;
        }

        public Vector2 GetSize() => size;

        public float GetRadius()
        {
            return size.magnitude * 0.5f;
        }

        public bool IsInside(Vector2 position)
        {
            Vector2 center = GetCenter();
            Vector2 half = size * 0.5f;

            Vector2 min = center - half;
            Vector2 max = center + half;

            return
                position.x >= min.x &&
                position.x <= max.x &&
                position.y >= min.y &&
                position.y <= max.y;
        }
    }
}
