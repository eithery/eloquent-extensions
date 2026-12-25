namespace EloquentExtensions;


public static class DictionaryExtensions
{
    public static IDictionary<TKey, TValue> Merge<TKey, TValue>(
        this IDictionary<TKey, TValue> dict,
        params IDictionary<TKey, TValue>[] dictsToMerge
    )
    {
        ArgumentNullException.ThrowIfNull(dict);
        ArgumentNullException.ThrowIfNull(dictsToMerge);
        foreach (var d in dictsToMerge)
            ArgumentNullException.ThrowIfNull(d, nameof(dictsToMerge));

        foreach (var d in dictsToMerge)
        {
            foreach (var key in d.Keys)
                dict[key] = d[key];
        }
        return dict;
    }
}
