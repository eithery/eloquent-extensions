// Eithery: Eloquent Extensions
// Class ListExtensions
// Contains extension methods for IList<T> interface
//
using System;
using System.Collections.Generic;

namespace EloquentExtensions
{
    public static class ListExtensions
    {
        public static void AddRange<T>(this IList<T> list, IEnumerable<T> items) => list.DoAddRange(items);

        public static void AddRange<T>(this IList<T> list, params T[] items) => list.DoAddRange(items);


        public static bool AddIf<T>(this IList<T> list, T value, Func<IList<T>,T,bool> condition)
        {
            Guard.NotNull(list, nameof(list));
            Guard.NotNull(condition, nameof(condition));

            var toBeAdded = condition(list, value);
            if (toBeAdded)
                list.Add(value);
            return toBeAdded;
        }


        private static void DoAddRange<T>(this IList<T> list, IEnumerable<T> items)
        {
            Guard.NotNull(list, nameof(list));
            Guard.NotNull(items, nameof(items));

            if (list is List<T>)
                ((List<T>)list).AddRange(items);
            else
            {
                foreach (var item in items)
                    list.Add(item);
            }
        }
    }
}
