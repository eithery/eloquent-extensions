// Eithery: Eloquent Extensions
// Class TestDisplayNameAttribute
// A display name attribute allowed on enums and their members, used for test purposes
//
using System;
using System.ComponentModel;

namespace EloquentExtensions.Specs
{
    [AttributeUsage(AttributeTargets.All)]
    internal class TestDisplayNameAttribute : DisplayNameAttribute
    {
        public TestDisplayNameAttribute(string displayName) : base(displayName) { }
    }
}
