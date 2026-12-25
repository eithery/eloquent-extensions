namespace EloquentExtensions.Tests;


public class GuardSpec
{
    private const string PARAMETER_NAME = "parameterName";
    private const string VALUE_CANNOT_BE_NULL = "Value cannot be null.";
    private const string VALUE_CANNOT_BE_BLANK = "Value cannot be a blank string.";


    public class NotBlank
    {
        [Fact]
        public void It_does_nothing_for_non_blank_string_value()
        {
            var exception = Record.Exception(() => Guard.NotBlank("valid string", "parameterName"));
            exception.Should().BeNull();
        }


        [Fact]
        public void It_raises_an_exception_for_null_string_argument_value()
        {
            var exception = Record.Exception(() => Guard.NotBlank(null, "parameterName"));
            exception.Should().BeOfType<ArgumentNullException>();
            exception.Message.Should().Contain(VALUE_CANNOT_BE_NULL);
            exception.Message.Should().Contain(PARAMETER_NAME);
        }


        [Fact]
        public void It_raises_an_exception_for_blank_string_argument_value()
        {
            var exception = Record.Exception(() => Guard.NotBlank("\t  \r\n ", "parameterName"));
            exception.Should().BeOfType<ArgumentException>();
            exception.Message.Should().Contain(VALUE_CANNOT_BE_BLANK);
            exception.Message.Should().Contain(PARAMETER_NAME);
        }


        [Fact]
        public void It_uses_a_passed_exception_message()
        {
            const string expectedMessage = "Something wrong happens";
            var exception = Record.Exception(() => Guard.NotBlank("", "parameterName", expectedMessage));
            exception.Message.Should().Contain(expectedMessage);
            exception.Message.Should().Contain(PARAMETER_NAME);
        }
    }
}
