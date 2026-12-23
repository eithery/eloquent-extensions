using System.ComponentModel;

namespace EloquentExtensions.Tests;


[AttributeUsage(AttributeTargets.All)]
internal class TestDisplayNameAttribute : DisplayNameAttribute
{
    public TestDisplayNameAttribute(string displayName) : base(displayName) { }
}
