// Eithery: Eloquent Extensions
// Class TypeExtensions
// Contains extension methods for System.Reflection.Type class
//
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace EloquentExtensions
{
    public static class TypeExtensions
    {
        public static bool HasProperty(this Type type, string propertyName, bool includeNonPublic=false)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotBlank(propertyName, nameof(propertyName));

            var bindingFlags = BindingFlags.Instance | BindingFlags.Public;
            if (includeNonPublic)
                bindingFlags |= BindingFlags.NonPublic;
            return type.GetProperty(propertyName.Trim(), bindingFlags) != null;
        }


        public static bool IsEnumerable(this Type type)
        {
            Guard.NotNull(type, nameof(type));
            if (type == typeof(string))
                return false;
            return typeof(IEnumerable<>).IsAssignableFrom(type) ||
                typeof(IEnumerable).IsAssignableFrom(type);
        }
    }
}
