using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration
{
    [CreateAssetMenu(menuName = "Combat/Skills Collection")]
    public class SkillsCollection : ScriptableObject
    {
        [SerializeField] private List<SkillDefinition> availableSkills;

        public IReadOnlyList<SkillDefinition> AvailableSkills => availableSkills;
    }
}