using System.Collections;
using System.Reflection;

namespace EloquentExtensions;


public static class TypeExtensions
{
    public static bool HasProperty(this Type type, string propertyName, bool includeNonPublic = false)
    {
        ArgumentNullException.ThrowIfNull(type);
        Guard.NotBlank(propertyName, nameof(propertyName));

        var bindingFlags = BindingFlags.Instance | BindingFlags.Public;
        if (includeNonPublic)
            bindingFlags |= BindingFlags.NonPublic;
        return type.GetProperty(propertyName.Trim(), bindingFlags) != null;
    }


    public static bool IsEnumerable(this Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (type == typeof(string))
            return false;
        return typeof(IEnumerable<>).IsAssignableFrom(type) ||
            typeof(IEnumerable).IsAssignableFrom(type);
    }
}
