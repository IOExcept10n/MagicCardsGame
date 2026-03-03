using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using UnityEngine;

public class HackSkillFiller : MonoBehaviour
{
    public SkillComponent Component;
    public List<SkillDefinition> SkillsToAdd;

    private void Start()
    {
        SkillsToAdd.ForEach(Component.AddSkill);
    }
}
