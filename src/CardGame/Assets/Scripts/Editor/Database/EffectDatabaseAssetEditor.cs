using UnityEditor;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;

namespace Assets.Scripts.Editor.Database
{
    [CustomEditor(typeof(EffectDatabaseAsset))]
    public class EffectDatabaseAssetEditor
        : DatabaseAssetEditor<EffectDatabaseAsset, EffectDefinition>
    {
        protected override SerializedProperty GetListProperty()
        {
            return serializedObject.FindProperty("effects");
        }
    }
}
