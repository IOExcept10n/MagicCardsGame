using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class CollectionExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<T> ForEach<T>(this IEnumerable<T> items, Action<T> todo)
        {
            foreach (var item in items)
            {
                todo(item);
            }
            return items;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable ForEach(this IEnumerable items, Action<object> todo)
        {
            foreach (var item in items)
            {
                todo(item);
            }
            return items;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Pop<T>(this IList<T> list) => list.Pop(list.Count - 1);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Pop<T>(this IList<T> list, int i)
        {
            var item = list[i];
            list.RemoveAt(i);
            return item;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IEnumerable<T> EmptyIfNull<T>(this IEnumerable<T> items) => items ?? Enumerable.Empty<T>();
    }
}
