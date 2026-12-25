using System.Reflection;

namespace EloquentExtensions.Tests;


public class PropertyInfoExtensionsSpec
{
    public class IsStatic
    {
        [Fact]
        public void It_returns_true_for_static_properties()
        {
            GetProperty<Customer>("TotalCount").IsStatic().Should().BeTrue();
            GetProperty<Thread>("CurrentThread").IsStatic().Should().BeTrue();
        }


        [Fact]
        public void It_returns_false_for_instance_properties()
        {
            GetProperty<Customer>("Name").IsStatic().Should().BeFalse();
            GetProperty<string>("Length").IsStatic().Should().BeFalse();
        }


        [Fact]
        public void It_supports_non_public_properties()
        {
            GetProperty<Customer>("PrivateStaticProperty").IsStatic().Should().BeTrue();
            GetProperty<Customer>("InternalName").IsStatic().Should().BeFalse();
        }


        [Fact]
        public void It_supports_properties_with_setter_only() =>
            GetProperty<Customer>("SetterOnlyProperty").IsStatic().Should().BeTrue();


        [Fact]
        public void It_raises_an_error_for_null_property_info()
        {
            PropertyInfo propertyInfo = null;
            var exception = Record.Exception(() => propertyInfo.IsStatic());
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    private static PropertyInfo GetProperty<T>(string propertyName) =>
        typeof(T).GetProperty(propertyName,
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
}
