using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    public struct SkillContext
    {
        public Character Source;
        public Vector2? WorldPoint;
        public  Vector2? Direction;
        public GameObject Target;

        // ISkillUser User; // player / AI / effect
    }
}