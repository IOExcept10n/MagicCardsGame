using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration
{
    [CreateAssetMenu(menuName = "Summon Configuration")]
    public class SummonConfiguration : ScriptableObject
    {
        [SerializeField] private Character prefab;
        [SerializeField] private AIConfiguration aiConfiguration;
        [SerializeField] private SkillsCollection skillsCollection;

        public AIConfiguration AIConfiguration => aiConfiguration;

        public SkillsCollection SkillsCollection => skillsCollection;

        public Character Prefab => prefab;
    }
}
