// Eithery: Eloquent Extensions
// Class EnumerableExtensions
// Contains extension methods for IEnumerable<T> interface
//
using System.Collections.Generic;
using System.Linq;

namespace EloquentExtensions
{
    public static class EnumerableExtensions
    {
        public static string Join(this IEnumerable<string> source, string separator="")
        {
            Guard.NotNull(source, nameof(source));

            var parts = from s in source where s.IsNotBlank() select s;
            return parts.Any()
                ? parts.Aggregate((res, next) => res + separator + next)
                : "";
        }
    }
}
