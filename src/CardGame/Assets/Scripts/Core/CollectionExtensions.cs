using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MIDIFrogs.CardGame.Core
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
    }
}
