using System;
using System.Collections.Generic;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Inventory.Shared
{
    public class FilterController<T>
    {
        private Func<T, bool> filter = _ => true;
        private string search = "";

        public void SetFilter(Func<T, bool> filter)
        {
            this.filter = filter;
        }

        public void SetSearch(string search)
        {
            this.search = search;
        }

        public IEnumerable<T> Apply(IEnumerable<T> source)
        {
            return source.Where(x =>
                filter(x) &&
                MatchesSearch(x));
        }

        private bool MatchesSearch(T item)
        {
            return string.IsNullOrEmpty(search) || item.ToString().Contains(search);
        }
    }
}
