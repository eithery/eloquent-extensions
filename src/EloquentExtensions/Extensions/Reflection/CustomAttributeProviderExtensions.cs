using System.ComponentModel;
using System.Reflection;

namespace EloquentExtensions;


public static class CustomAttributeProviderExtensions
{
    public static bool HasAttribute<T>(this ICustomAttributeProvider source, bool inherit = false)
        where T : Attribute => source.GetAttributes<T>(inherit).Any();


    public static T? GetAttribute<T>(this ICustomAttributeProvider source, bool inherit = false)
        where T : Attribute
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.GetAttributes<T>(inherit).FirstOrDefault();
    }


    public static IEnumerable<T> GetAttributes<T>(
        this ICustomAttributeProvider source,
        bool inherit = false)
        where T : Attribute =>
        source.GetCustomAttributes<T>(inherit).OfType<T>();


    public static bool IsBrowsable(this ICustomAttributeProvider source)
    {
        var browsableAttribute = source.GetAttribute<BrowsableAttribute>();
        return browsableAttribute?.Browsable ?? true;
    }


    private static object[] GetCustomAttributes<T>(this ICustomAttributeProvider source, bool inherit)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.GetCustomAttributes(typeof(T), inherit);
    }
}
