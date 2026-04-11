using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared
{
    public abstract class GridView<TData, TItemView> : MonoBehaviour
    where TItemView : MonoBehaviour
    {
        [SerializeField] private Transform container;
        [SerializeField] private TItemView prefab;

        private readonly List<TItemView> items = new();

        public void SetData(IEnumerable<TData> data)
        {
            Clear();

            foreach (var d in data)
            {
                var view = Instantiate(prefab, container);
                Bind(view, d);
                items.Add(view);
            }

            if (items.Count > 0)
                EventSystem.current.SetSelectedGameObject(items[0].gameObject);
        }

        protected abstract void Bind(TItemView view, TData data);

        private void Clear()
        {
            foreach (var item in items)
                Destroy(item.gameObject);

            items.Clear();
        }
    }
}
