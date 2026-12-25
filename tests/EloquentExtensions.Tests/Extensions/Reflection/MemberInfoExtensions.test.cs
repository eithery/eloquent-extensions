using System.Reflection;

namespace EloquentExtensions.Tests;


public class MemberInfoExtensionsSpec
{
    public class GetDisplayName
    {
        [Fact]
        public void It_returns_a_name_defined_by_the_attribute()
        {
            typeof(Customer).GetDisplayName().Should().Be("Dummy customer");
            typeof(ActivationMode).GetDisplayName().Should().Be("Available activation modes");
            typeof(Individual).GetProperty("LastName").GetDisplayName().Should().Be("Customer last name");
        }


        [Fact]
        public void It_returns_a_display_name_defined_on_the_base_class()
        {
            typeof(Individual).GetDisplayName(inherit: true).Should().Be("Dummy customer");
            typeof(Individual).GetDisplayName(inherit: false).Should().Be("Individual");
        }


        [Fact]
        public void It_returns_a_default_member_name_when_not_marked_by_attribute()
        {
            typeof(Customer).GetProperty("Name").GetDisplayName().Should().Be("Name");
            typeof(SampleAttribute).GetDisplayName().Should().Be("SampleAttribute");
        }


        [Fact]
        public void It_raises_an_exception_for_null_member_info()
        {
            MemberInfo memberInfo = null;
            var exception = Record.Exception(() => memberInfo.GetDisplayName());
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }
}
