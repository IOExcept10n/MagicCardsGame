using UnityEditor;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;

namespace Assets.Scripts.Editor.Database
{
    [CustomEditor(typeof(CardDatabaseAsset))]
    public class CardDatabaseAssetEditor
        : DatabaseAssetEditor<CardDatabaseAsset, CardDefinition>
    {
        protected override SerializedProperty GetListProperty()
        {
            return serializedObject.FindProperty("cards");
        }
    }
}
