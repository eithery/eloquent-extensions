using System.ComponentModel;
using System.Reflection;

namespace EloquentExtensions.Tests;


[Subject(nameof(CustomAttributeProviderExtensions))]
public class CustomAttributeProviderExtensionsSpec
{
    static PropertyInfo nameProperty;

    Establish context = () => nameProperty = typeof(Customer).GetProperty("Name");

    class HasAttribute
    {
        It returns_true_for_existing_attribute = () =>
        {
            typeof(Customer).HasAttribute<SampleAttribute>().Should().BeTrue();
            typeof(Customer).HasAttribute<DisplayNameAttribute>().Should().BeTrue();
            typeof(Customer).HasAttribute<TypeConverterAttribute>().Should().BeTrue();
            nameProperty.HasAttribute<BrowsableAttribute>().Should().BeTrue();
        };

        It returns_false_for_missing_attribute = () =>
        {
            typeof(Customer).HasAttribute<BrowsableAttribute>().Should().BeFalse();
            typeof(Individual).HasAttribute<DisplayNameAttribute>().Should().BeFalse();
            nameProperty.HasAttribute<DisplayNameAttribute>().Should().BeFalse();
        };

        It finds_attributes_defined_on_the_base_class = () =>
        {
            typeof(Individual).HasAttribute<DisplayNameAttribute>(inherit: true).Should().BeTrue();
            typeof(Individual).HasAttribute<SampleAttribute>(inherit: true).Should().BeTrue();
            typeof(Individual).HasAttribute<SampleAttribute>(inherit: false).Should().BeFalse();
        };

        It raises_an_exception_for_null_source = () =>
        {
            ICustomAttributeProvider source = null;
            var exception = Catch.Exception(() => source.HasAttribute<DisplayNameAttribute>());
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }


    class GetAttribute
    {
        It returns_the_given_attribute_instance = () =>
        {
            var attr = typeof(Customer).GetAttribute<DisplayNameAttribute>();
            attr.Should().NotBeNull();
            attr.Should().BeOfType<DisplayNameAttribute>();
            attr.DisplayName.Should().Be("Dummy customer");

            var browsableAttr = nameProperty.GetAttribute<BrowsableAttribute>();
            browsableAttr.Should().NotBeNull();
            browsableAttr.Browsable.Should().BeFalse();
        };

        It returns_the_given_attribute_defined_on_the_base_class = () =>
        {
            var sampleAttribute = typeof(Individual).GetAttribute<SampleAttribute>(inherit: true);
            sampleAttribute.Should().NotBeNull();
            sampleAttribute.Should().BeOfType<SampleAttribute>();
            sampleAttribute.DummyProperty.Should().Be("Sample1");

            var attr = typeof(Individual).GetAttribute<SampleAttribute>(inherit: false);
            attr.Should().BeNull();
        };

        It returns_null_when_the_given_attribute_is_missing = () =>
        {
            typeof(Customer).GetAttribute<BrowsableAttribute>().Should().BeNull();
            typeof(Individual).GetAttribute<DisplayNameAttribute>().Should().BeNull();
            nameProperty.HasAttribute<DisplayNameAttribute>().Should().BeFalse();
        };

        It raises_an_exception_for_null_source = () =>
        {
            ICustomAttributeProvider source = null;
            var exception = Catch.Exception(() => source.GetAttribute<DisplayNameAttribute>());
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }


    class GetAttributes
    {
        It returns_a_collection_of_attributes = () =>
        {
            var attributes = typeof(Customer).GetAttributes<SampleAttribute>();
            attributes.Should().NotBeEmpty();
            attributes.Count().Should().Be(2);
            attributes.Select(a => a.DummyProperty).Should().Equal(["Sample1", "Sample2"]);

            var browsableAttrs = nameProperty.GetAttributes<BrowsableAttribute>();
            browsableAttrs.Should().NotBeEmpty();
            browsableAttrs.First().Browsable.Should().BeFalse();
        };

        It returns_attributes_defined_on_the_base_class = () =>
        {
            var attributes = typeof(Individual).GetAttributes<DisplayNameAttribute>(inherit: true);
            attributes.Should().NotBeEmpty();
            attributes.Count().Should().Be(1);
            attributes.First().DisplayName.Should().Be("Dummy customer");

            attributes = typeof(Individual).GetAttributes<DisplayNameAttribute>(inherit: false);
            attributes.Should().BeEmpty();
        };

        It returns_an_empty_collection_for_missing_attributes = () =>
        {
            typeof(Individual).GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
            nameProperty.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
        };

        It raises_an_exception_for_null_source = () =>
        {
            ICustomAttributeProvider source = null;
            var exception = Catch.Exception(() => source.GetAttributes<DisplayNameAttribute>());
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }


    class IsBrowsable
    {
        It returns_the_value_of_browsable_attribute = () =>
        {
            typeof(Individual).IsBrowsable().Should().BeTrue();
            nameProperty.IsBrowsable().Should().BeFalse();
        };

        It returns_true_for_a_property_not_marked_by_browsable_attribute = () =>
        {
            typeof(Customer).IsBrowsable().Should().BeTrue();
            var lastNameProperty = typeof(Individual).GetProperty("LastName");
            lastNameProperty.IsBrowsable().Should().BeTrue();
        };

        It raises_an_exception_for_null_source = () =>
        {
            ICustomAttributeProvider source = null;
            var exception = Catch.Exception(() => source.IsBrowsable());
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }
}
