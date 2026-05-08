using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.Zones
{
    public class StaticZoneProvider : IZoneProvider
    {
        private readonly Vector2 center;
        private readonly Vector2 size;

        public StaticZoneProvider(Vector2 center, Vector2 size)
        {
            this.center = center;
            this.size = size;
        }

        public Vector2 GetCenter() => center;

        public Vector2 GetSize() => size;

        public float GetRadius()
        {
            return size.magnitude * 0.5f;
        }

        public bool IsInside(Vector2 position)
        {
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
