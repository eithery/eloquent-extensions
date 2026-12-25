namespace EloquentExtensions.Tests;


public class EnumHelperSpec
{
    public class GetNames
    {
        [Fact]
        public void It_returns_names_for_all_enum_members()
        {
            EnumHelper.GetNames(typeof(Seasons)).Should().Equal([
                "Winter",
                "Spring",
                "Summer",
                "Fall"
            ]);
            EnumHelper.GetNames(typeof(DayOfWeek)).Should().Equal(Enum.GetNames(typeof(DayOfWeek)));
        }


        [Fact]
        public void It_uses_display_name_attribute_to_get_names()
        {
            EnumHelper.GetNames(typeof(ActivationMode)).Should().Equal([
                "Undefined",
                "Singleton mode",
                "Single call mode",
                "Client activation",
                "Other",
                "   "
            ]);
        }


        [Fact]
        public void It_raises_an_exception_for_null_enum_type()
        {
            Type enumType = null;
            var exception = Record.Exception(() => EnumHelper.GetNames(enumType));
            exception.Should().BeOfType<ArgumentNullException>();
        }


        [Fact]
        public void It_raises_an_exception_for_when_the_type_is_not_a_enum()
        {
            var exception = Record.Exception(() => EnumHelper.GetNames(typeof(Customer)));
            exception.Should().BeOfType<NotSupportedException>();
        }
    }


    public class GetNames_T
    {
        [Fact]
        public void It_returns_names_for_all_enum_members()
        {
            EnumHelper.GetNames<Seasons>().Should().Equal([
                "Winter",
                "Spring",
                "Summer",
                "Fall"
            ]);
            EnumHelper.GetNames<DayOfWeek>().Should().Equal(Enum.GetNames(typeof(DayOfWeek)));
        }


        [Fact]
        public void It_uses_display_name_attribute_to_get_names()
        {
            EnumHelper.GetNames<ActivationMode>().Should().Equal([
                "Undefined",
                "Singleton mode",
                "Single call mode",
                "Client activation",
                "Other",
                "   "
            ]);
        }
    }
}
