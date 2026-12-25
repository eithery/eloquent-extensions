namespace EloquentExtensions;


public static class EnumerableExtensions
{
    public static string Join(this IEnumerable<string?> source, string separator = "")
    {
        ArgumentNullException.ThrowIfNull(source);

        var parts = from s in source where s.IsNotBlank() select s;
        return parts.Any()
            ? parts.Aggregate((res, next) => res + separator + next)
            : "";
    }
}
