using System.Reflection;

namespace EloquentExtensions.Tests;


[Subject(typeof(PropertyInfoExtensions))]
public class PropertyInfoExtensionsSpec
{
    class IsStatic
    {
        It returns_true_for_static_properties = () =>
        {
            GetProperty<Customer>("TotalCount").IsStatic().Should().BeTrue();
            GetProperty<Thread>("CurrentThread").IsStatic().Should().BeTrue();
        };

        It returns_false_for_instance_properties = () =>
        {
            GetProperty<Customer>("Name").IsStatic().Should().BeFalse();
            GetProperty<string>("Length").IsStatic().Should().BeFalse();
        };

        It supports_non_public_properties = () =>
        {
            GetProperty<Customer>("PrivateStaticProperty").IsStatic().Should().BeTrue();
            GetProperty<Customer>("InternalName").IsStatic().Should().BeFalse();
        };

        It supports_properties_with_setter_only = () =>
            GetProperty<Customer>("SetterOnlyProperty").IsStatic().Should().BeTrue();

        It raises_an_error_for_null_property_info = () =>
        {
            PropertyInfo propertyInfo = null;
            var exception = Catch.Exception(() => propertyInfo.IsStatic());
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }


    private static PropertyInfo GetProperty<T>(string propertyName) =>
        typeof(T).GetProperty(propertyName,
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
}
