using UnityEditor;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;

namespace Assets.Scripts.Editor.Database
{
    [CustomEditor(typeof(SkillDatabaseAsset))]
    public class SkillDatabaseAssetEditor
        : DatabaseAssetEditor<SkillDatabaseAsset, SkillDefinition>
    {
        protected override SerializedProperty GetListProperty()
        {
            return serializedObject.FindProperty("skills");
        }
    }
}
