namespace EloquentExtensions.Tests;


[Subject(typeof(BooleanExtensions))]
public class BooleanExtensionsSpec
{
    class ToYesNo
    {
        It returns_yes_when_true = () => true.ToYesNo().Should().Be("yes");

        It returns_no_when_false = () => false.ToYesNo().Should().Be("no");
    }


    class ToYesNo_Nullable
    {
        It returns_yes_for_true = () =>
        {
            bool? value = true;
            value.ToYesNo().Should().Be("yes");
            value.ToYesNo("undefined").Should().Be("yes");
        };

        It returns_no_for_false = () =>
        {
            bool? value = false;
            value.ToYesNo().Should().Be("no");
            value.ToYesNo("undefined").Should().Be("no");
        };

        It returns_empty_string_for_null = () =>
        {
            bool? value = null;
            value.ToYesNo().Should().BeEmpty();
            value.ToYesNo().Should().Be("");
        };

        It returns_nullValue_argument_for_null = () =>
        {
            bool? value = null;
            value.ToYesNo("undefined").Should().Be("undefined");
            value.ToYesNo("").Should().Be("");
            value.ToYesNo("").Should().BeEmpty();
            value.ToYesNo(null).Should().BeNull();
        };
    }


    class ToOneZero
    {
        It returns_1_for_true = () => true.ToOneZero().Should().Be(1);

        It returns_0_for_false = () => false.ToOneZero().Should().Be(0);
    }


    class ToOneZero_Nullable
    {
        It returns_1_for_true = () =>
        {
            bool? value = true;
            value.ToOneZero().Should().Be(1);
            value.ToOneZero(-1).Should().Be(1);
        };

        It returns_0_for_false = () =>
        {
            bool? value = false;
            value.ToOneZero().Should().Be(0);
            value.ToOneZero(-1).Should().Be(0);
        };

        It returns_null_for_null = () =>
        {
            bool? value = null;
            value.ToOneZero().Should().BeNull();
        };

        It returns_nullValue_argument_for_null = () =>
        {
            bool? value = null;
            value.ToOneZero(-1).Should().Be(-1);
            value.ToOneZero(null).Should().BeNull();
            value.ToOneZero(1).Should().Be(1);
        };
    }
}
