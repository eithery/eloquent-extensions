namespace EloquentExtensions;


public static class ListExtensions
{
    public static void AddRange<T>(this IList<T> list, IEnumerable<T> items) => list.DoAddRange(items);

    public static void AddRange<T>(this IList<T> list, params T[] items) => list.DoAddRange(items);


    public static bool AddIf<T>(this IList<T> list, T value, Func<IList<T>, T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(condition);

        var toBeAdded = condition(list, value);
        if (toBeAdded)
            list.Add(value);
        return toBeAdded;
    }


    private static void DoAddRange<T>(this IList<T> list, IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(items);

        if (list is List<T> actualList)
        {
            actualList.AddRange(items);
        }
        else
        {
            foreach (var item in items)
                list.Add(item);
        }
    }
}
