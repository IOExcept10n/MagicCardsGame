using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.Zones
{
    public class ColliderZoneProvider : IZoneProvider
    {
        private readonly Collider2D collider;

        public ColliderZoneProvider(Collider2D collider)
        {
            this.collider = collider;
        }

        public Vector2 GetCenter() => collider.bounds.center;

        public float GetRadius()
        {
            return Mathf.Max(collider.bounds.extents.x, collider.bounds.extents.y);
        }

        public Vector2 GetSize() => collider.bounds.size;

        public bool IsInside(Vector2 position)
            => collider.OverlapPoint(position);
    }
}
