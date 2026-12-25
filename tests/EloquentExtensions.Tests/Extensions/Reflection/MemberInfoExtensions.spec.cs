using System.Reflection;

namespace EloquentExtensions.Tests;


[Subject(nameof(MemberInfoExtensions))]
public class MemberInfoExtensionsSpec
{
    class GetDisplayName
    {
        It returns_a_name_defined_by_the_attribute = () =>
        {
            typeof(Customer).GetDisplayName().Should().Be("Dummy customer");
            typeof(ActivationMode).GetDisplayName().Should().Be("Available activation modes");
            typeof(Individual).GetProperty("LastName").GetDisplayName().Should().Be("Customer last name");
        };

        It returns_a_display_name_defined_on_the_base_class = () =>
        {
            typeof(Individual).GetDisplayName(inherit: true).Should().Be("Dummy customer");
            typeof(Individual).GetDisplayName(inherit: false).Should().Be("Individual");
        };

        It returns_a_default_member_name_when_not_marked_by_attribute = () =>
        {
            typeof(Customer).GetProperty("Name").GetDisplayName().Should().Be("Name");
            typeof(SampleAttribute).GetDisplayName().Should().Be("SampleAttribute");
        };

        It raises_an_exception_for_null_member_info = () =>
        {
            MemberInfo memberInfo = null;
            var exception = Catch.Exception(() => memberInfo.GetDisplayName());
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }
}
