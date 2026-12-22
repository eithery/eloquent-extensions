// Eithery: Eloquent Extensions
// Class MemberInfoExtensions
// Contains extension methods for System.Reflection.MemberInfo class
//
using System.ComponentModel;
using System.Reflection;

namespace EloquentExtensions
{
    public static class MemberInfoExtensions
    {
        public static string GetDisplayName(this MemberInfo memberInfo, bool inherit=false)
        {
            var attr = memberInfo.GetAttribute<DisplayNameAttribute>(inherit);
            return attr?.DisplayName ?? memberInfo.Name;
        }
    }
}
