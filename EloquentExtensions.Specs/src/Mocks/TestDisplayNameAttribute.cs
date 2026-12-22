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
