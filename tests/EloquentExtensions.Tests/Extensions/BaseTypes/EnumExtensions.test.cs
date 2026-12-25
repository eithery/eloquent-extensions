using System.ComponentModel;
using System.Xml.Serialization;

namespace EloquentExtensions.Tests;


public class EnumExtensionsSpec
{
    public class GetAttributes
    {
        [Fact]
        public void It_returns_a_collection_of_attributes()
        {
            var attributes = ActivationMode.Singleton.GetAttributes<DisplayNameAttribute>();
            attributes.Should().NotBeEmpty();
            attributes.Count().Should().Be(1);
            attributes.First().DisplayName.Should().Be("Singleton mode");
        }


        [Fact]
        public void It_returns_multiple_attributes()
        {
            var attributes = ActivationMode.Client.GetAttributes<XmlElementAttribute>();
            attributes.Should().NotBeEmpty();
            attributes.Count().Should().Be(3);
            attributes.Should().Equal([
                new XmlElementAttribute(),
                new XmlElementAttribute("SomeName"),
                new XmlElementAttribute(typeof(ActivationMode))
            ]);
        }


        [Fact]
        public void It_returns_an_empty_collection_if_no_attributes_defined()
        {
            DayOfWeek.Sunday.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
            ActivationMode.SingleCall.GetAttributes<XmlElementAttribute>().Should().BeEmpty();
        }


        [Fact]
        public void It_returns_an_empty_collection_for_out_of_range_enum_element()
        {
            const DayOfWeek day = (DayOfWeek)224;
            const ActivationMode activationMode = (ActivationMode)(-123);
            day.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
            activationMode.GetAttributes<DisplayNameAttribute>().Should().BeEmpty();
        }


        [Fact]
        public void It_raises_an_exception_for_null_source()
        {
            var exception = Record.Exception(() => EnumExtensions.GetAttributes<DisplayNameAttribute>(null));
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    public class GetDisplayName
    {
        [Fact]
        public void It_returns_display_name_for_the_enum_member() =>
            DayOfWeek.Sunday.GetDisplayName().Should().Be("Sunday");


        [Fact]
        public void It_uses_display_name_attribute_to_get_a_name()
        {
            ActivationMode.SingleCall.GetDisplayName().Should().Be("Single call mode");
            ActivationMode.Failed.GetDisplayName().Should().Be("   ");
        }


        [Fact]
        public void It_raises_an_exception_for_null_source()
        {
            Enum enumMember = null;
            var exception = Record.Exception(enumMember.GetDisplayName);
            exception.Should().BeOfType<ArgumentNullException>();
        }


        [Fact]
        public void It_returns_null_when_enum_member_does_not_have_corresponding_field()
        {
            const DayOfWeek day = (DayOfWeek)224;
            const ActivationMode activationMode = (ActivationMode)(-123);
            day.GetDisplayName().Should().BeNull();
            activationMode.GetDisplayName().Should().BeNull();
        }
    }
}
