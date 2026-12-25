namespace EloquentExtensions.Tests;


public class BooleanExtensionsSpec
{
    public class ToYesNo
    {
        [Fact]
        public void It_returns_yes_when_true() => true.ToYesNo().Should().Be("yes");


        [Fact]
        public void It_returns_no_when_false() => false.ToYesNo().Should().Be("no");
    }


    public class ToYesNo_Nullable
    {
        [Fact]
        public void It_returns_yes_for_true()
        {
            bool? value = true;
            value.ToYesNo().Should().Be("yes");
            value.ToYesNo("undefined").Should().Be("yes");
        }


        [Fact]
        public void It_returns_no_for_false()
        {
            bool? value = false;
            value.ToYesNo().Should().Be("no");
            value.ToYesNo("undefined").Should().Be("no");
        }


        [Fact]
        public void It_returns_empty_string_for_null()
        {
            bool? value = null;
            value.ToYesNo().Should().BeEmpty();
            value.ToYesNo().Should().Be("");
        }


        [Fact]
        public void It_returns_nullValue_argument_for_null()
        {
            bool? value = null;
            value.ToYesNo("undefined").Should().Be("undefined");
            value.ToYesNo("").Should().Be("");
            value.ToYesNo("").Should().BeEmpty();
            value.ToYesNo(null).Should().BeNull();
        }
    }


    public class ToOneZero
    {
        [Fact]
        public void It_returns_1_for_true() => true.ToOneZero().Should().Be(1);


        [Fact]
        public void It_returns_0_for_false() => false.ToOneZero().Should().Be(0);
    }


    public class ToOneZero_Nullable
    {
        [Fact]
        public void It_returns_1_for_true()
        {
            bool? value = true;
            value.ToOneZero().Should().Be(1);
            value.ToOneZero(-1).Should().Be(1);
        }


        [Fact]
        public void It_returns_0_for_false()
        {
            bool? value = false;
            value.ToOneZero().Should().Be(0);
            value.ToOneZero(-1).Should().Be(0);
        }


        [Fact]
        public void It_returns_null_for_null()
        {
            bool? value = null;
            value.ToOneZero().Should().BeNull();
        }


        [Fact]
        public void It_returns_nullValue_argument_for_null()
        {
            bool? value = null;
            value.ToOneZero(-1).Should().Be(-1);
            value.ToOneZero(null).Should().BeNull();
            value.ToOneZero(1).Should().Be(1);
        }
    }
}
