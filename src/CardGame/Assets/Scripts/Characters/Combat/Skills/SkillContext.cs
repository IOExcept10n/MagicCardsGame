using UnityEngine;

namespace MIDIFrogs.CardGame.Characters.Combat.Skills
{
    public struct SkillContext
    {
        public GameObject Source;
        public Vector2? WorldPoint;
        public  Vector2? Direction;
        public GameObject Target;

        // ISkillUser User; // player / AI / effect
    }
}