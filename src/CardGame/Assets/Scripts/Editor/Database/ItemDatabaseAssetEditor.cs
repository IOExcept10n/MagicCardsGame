using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using UnityEditor;

namespace Assets.Scripts.Editor.Database
{
    [CustomEditor(typeof(ItemDatabaseAsset))]
    public class ItemDatabaseAssetEditor
        : DatabaseAssetEditor<ItemDatabaseAsset, ItemDefinition>
    {
        protected override SerializedProperty GetListProperty()
        {
            return serializedObject.FindProperty("items");
        }
    }
}
