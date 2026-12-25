using System.Reflection;

namespace EloquentExtensions;


public static class PropertyInfoExtensions
{
    public static bool IsStatic(this PropertyInfo propertyInfo)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);
        var method = propertyInfo.GetGetMethod(true) ?? propertyInfo.GetSetMethod(true);
        return method!.IsStatic;
    }
}
