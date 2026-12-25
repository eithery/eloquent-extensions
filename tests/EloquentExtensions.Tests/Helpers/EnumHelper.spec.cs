namespace EloquentExtensions.Tests;


[Subject(typeof(EnumHelper))]
public class EnumHelperSpec
{
    class GetNames
    {
        It returns_names_for_all_enum_members = () =>
        {
            EnumHelper.GetNames(typeof(Seasons)).Should().Equal([
                "Winter",
                "Spring",
                "Summer",
                "Fall"
            ]);
            EnumHelper.GetNames(typeof(DayOfWeek)).Should().Equal(Enum.GetNames(typeof(DayOfWeek)));
        };

        It uses_display_name_attribute_to_get_names = () =>
        {
            EnumHelper.GetNames(typeof(ActivationMode)).Should().Equal([
                "Undefined",
                "Singleton mode",
                "Single call mode",
                "Client activation",
                "Other",
                "   "
            ]);
        };

        It raises_an_exception_for_null_enum_type = () =>
        {
            Type enumType = null;
            var exception = Catch.Exception(() => EnumHelper.GetNames(enumType));
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It raises_an_exception_for_when_the_type_is_not_a_enum = () =>
        {
            var exception = Catch.Exception(() => EnumHelper.GetNames(typeof(Customer)));
            exception.Should().BeOfType<NotSupportedException>();
        };
    }


    class GetNames_T
    {
        It returns_names_for_all_enum_members = () =>
        {
            EnumHelper.GetNames<Seasons>().Should().Equal([
                "Winter",
                "Spring",
                "Summer",
                "Fall"
            ]);
            EnumHelper.GetNames<DayOfWeek>().Should().Equal(Enum.GetNames(typeof(DayOfWeek)));
        };

        It uses_display_name_attribute_to_get_names = () =>
        {
            EnumHelper.GetNames<ActivationMode>().Should().Equal([
                "Undefined",
                "Singleton mode",
                "Single call mode",
                "Client activation",
                "Other",
                "   "
            ]);
        };
    }
}
