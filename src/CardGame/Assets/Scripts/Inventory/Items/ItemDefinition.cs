using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Item Definition")]
    public class ItemDefinition : ScriptableObject, IDefinition
    {
        [Header("General Info")]
        
        [SerializeField]
        [Tooltip("Unique identifier of the item. Must be unique across the entire items database.")]
        private string id;

        [SerializeField]
        [Tooltip("Display name of the item shown in UI.")]
        private string title;

        [SerializeField]
        [Tooltip("Visual icon representing the item in UI (inventory view).")]
        private Sprite icon;

        /// <summary>
        /// Unique identifier of the item.
        /// Should remain stable between game versions
        /// to preserve save data and references.
        /// </summary>
        public string Id => id;

        /// <summary>
        /// Localized or display-ready title of the item.
        /// </summary>
        public string Title => title;

        /// <summary>
        /// Sprite used to visually represent the item.
        /// </summary>
        public Sprite Icon => icon;
    }
}
