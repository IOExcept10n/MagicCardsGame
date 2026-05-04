using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public class AIZones
    {
        public Collider2D PatrolZone { get; }
        public Collider2D ChaseZone { get; }

        public AIZones(Collider2D patrol, Collider2D chase)
        {
            PatrolZone = patrol;
            ChaseZone = chase;
        }

        public Vector2 PatrolCenter => PatrolZone.bounds.center;
    }
}
