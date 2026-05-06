using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public class AIZones
    {
        public IZoneProvider PatrolZone { get; }
        public IZoneProvider ChaseZone { get; }

        public AIZones(IZoneProvider patrol, IZoneProvider chase)
        {
            PatrolZone = patrol;
            ChaseZone = chase;
        }

        public Vector2 PatrolCenter => PatrolZone.GetCenter();
    }
}
