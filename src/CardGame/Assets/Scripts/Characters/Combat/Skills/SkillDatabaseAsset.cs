using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    [CreateAssetMenu(menuName = "GameData/Skill Database")]
    public class SkillDatabaseAsset : ScriptableObject
    {
        [SerializeField] private List<SkillDefinition> skills;

        public IDefinitionDatabase<SkillDefinition> Create()
            => new DefinitionDatabase<SkillDefinition>(skills);
    }
}
