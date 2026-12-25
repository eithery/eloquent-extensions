using System.Collections;

namespace EloquentExtensions.Tests;


public class TypeExtensionsSpec
{
    public class HasProperty
    {
        [Fact]
        public void It_returns_true_for_existing_property()
        {
            typeof(Customer).HasProperty("Name").Should().BeTrue();
            typeof(Individual).HasProperty("LastName").Should().BeTrue();
            typeof(Individual).HasProperty("Name").Should().BeTrue();
            typeof(string).HasProperty("Length").Should().BeTrue();
        }


        [Fact]
        public void It_returns_false_for_a_missing_property()
        {
            typeof(Customer).HasProperty("Missing").Should().BeFalse();
            typeof(Individual).HasProperty("InternalName").Should().BeFalse();
            typeof(string).HasProperty("Id").Should().BeFalse();
        }


        [Fact]
        public void It_includes_non_public_properties_to_search()
        {
            typeof(Customer).HasProperty("InternalName", includeNonPublic: true).Should().BeTrue();
            typeof(Customer).HasProperty("InternalName", includeNonPublic: false).Should().BeFalse();
            typeof(Customer).HasProperty("PrivateName", includeNonPublic: true).Should().BeTrue();
        }


        [Fact]
        public void It_raises_an_exception_for_blank_property_name()
        {
            var exception = Record.Exception(() => typeof(Customer).HasProperty(null));
            exception.Should().BeOfType<ArgumentNullException>();
            exception = Record.Exception(() => typeof(Customer).HasProperty(""));
            exception.Should().BeOfType<ArgumentException>();
            exception = Record.Exception(() => typeof(Customer).HasProperty(" \t \r\n "));
            exception.Should().BeOfType<ArgumentException>();
        }


        [Fact]
        public void It_raises_an_exception_for_null_type()
        {
            Type type = null;
            var exception = Record.Exception(() => type.HasProperty("Name"));
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    public class IsEnumerable
    {
        [Fact]
        public void It_returns_true_for_enumerable_types_and_collections()
        {
            typeof(List<Customer>).IsEnumerable().Should().BeTrue();
            typeof(ArrayList).IsEnumerable().Should().BeTrue();
            typeof(IList).IsEnumerable().Should().BeTrue();
            typeof(ICollection).IsEnumerable().Should().BeTrue();
            typeof(ICollection<>).IsEnumerable().Should().BeTrue();
            typeof(string[]).IsEnumerable().Should().BeTrue();
        }


        [Fact]
        public void It_returns_false_for_non_enumerable_types()
        {
            typeof(Customer).IsEnumerable().Should().BeFalse();
            typeof(string).IsEnumerable().Should().BeFalse();
        }


        [Fact]
        public void It_raises_an_exception_for_null_type()
        {
            Type type = null;
            var exception = Record.Exception(() => type.IsEnumerable());
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }
}
