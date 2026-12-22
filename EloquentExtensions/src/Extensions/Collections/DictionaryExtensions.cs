// Eithery: Eloquent Extensions
// Class DictionaryExtensions
// Contains extension methods for IDictionary<TKey,TVal> interface
//
using System.Collections.Generic;

namespace EloquentExtensions
{
    public static class DictionaryExtensions
    {
        private const string NULL_DICTIONARY_MESSAGE = "Dictionaries to merge cannot be null.";


        public static IDictionary<TKey,TValue> Merge<TKey,TValue>(this IDictionary<TKey,TValue> dict,
            params IDictionary<TKey,TValue>[] dictsToMerge)
        {
            Guard.NotNull(dict, nameof(dict));
            Guard.NotNull(dictsToMerge, nameof(dictsToMerge));
            foreach (var d in dictsToMerge)
                Guard.NotNull(d, nameof(dictsToMerge), NULL_DICTIONARY_MESSAGE);

            foreach (var d in dictsToMerge)
            {
                foreach (var key in d.Keys)
                    dict[key] = d[key];
            }
            return dict;
        }
    }
}
