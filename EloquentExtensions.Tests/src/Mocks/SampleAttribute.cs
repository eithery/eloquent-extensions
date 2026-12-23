namespace EloquentExtensions.Tests;


[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
internal class SampleAttribute : Attribute
{
    public string DummyProperty { get; set; }
}
