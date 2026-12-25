using System.ComponentModel;
using System.Xml.Serialization;

namespace EloquentExtensions.Tests;


[Subject(typeof(EnumExtensions))]
public class EnumExtensionsSpec
{
    class GetAttributes
    {
        It returns_a_collection_of_attributes = () =>
        {
            var attributes = ActivationMode.Singleton.GetAttributes<DisplayNameAttribute>();
            attributes.Should().NotBeEmpty();
            attributes.Count().Should().Be(1);
            attributes.First().DisplayName.Should().Be("Singleton mode");
        };

        It returns_multiple_attributes = () =>
        {
            var attributes = ActivationMode.Client.GetAttributes<XmlElementAttribute>();
            attributes.Should().NotBeEmpty();
            attributes.Count().Should().Be(3);
            attributes.Should().Equal([
                new XmlElementAttribute(),
                new XmlElementAttribute("SomeName"),
                new XmlElementAttribute(typeof(ActivationMode))
            ]);
        };

        It returns_an_empty_collection_if_no_attributes_defined = () =>
        {
            DayOfWeek.Sunday.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
            ActivationMode.SingleCall.GetAttributes<XmlElementAttribute>().Should().BeEmpty();
        };

        It returns_an_empty_collection_for_out_of_range_enum_element = () =>
        {
            const DayOfWeek day = (DayOfWeek)224;
            const ActivationMode activationMode = (ActivationMode)(-123);
            day.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
            activationMode.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
        };

        It raises_an_exception_for_null_source = () =>
        {
            var exception = Catch.Exception(() => EnumExtensions.GetAttributes<DisplayNameAttribute>(null));
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }


    class GetDisplayName
    {
        It returns_display_name_for_the_enum_member = () =>
        {
            DayOfWeek.Sunday.GetDisplayName().Should().Be("Sunday");
        };

        It uses_display_name_attribute_to_get_a_name = () =>
        {
            ActivationMode.SingleCall.GetDisplayName().Should().Be("Single call mode");
            ActivationMode.Failed.GetDisplayName().Should().Be("   ");
        };

        It raises_an_exception_for_null_source = () =>
        {
            Enum enumMember = null;
            var exception = Catch.Exception(() => enumMember.GetDisplayName());
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It returns_null_when_enum_member_does_not_have_corresponding_field = () =>
        {
            const DayOfWeek day = (DayOfWeek)224;
            const ActivationMode activationMode = (ActivationMode)(-123);
            day.GetDisplayName().Should().BeNull();
            activationMode.GetDisplayName().Should().BeNull();
        };
    }
}
