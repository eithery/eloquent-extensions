namespace EloquentExtensions.Tests;


[Subject(typeof(EnumerableExtensions))]
public class EnumerableExtensionsSpec
{
    class Join
    {
        It concatenates_a_collection_of_strings = () =>
        {
            new[] { "1", "2", "3" }.Join(" ").Should().Be("1 2 3");
            new[] { "ClassName", "MethodName" }.Join(".").Should().Be("ClassName.MethodName");
            new[] { "07", "08", "1986" }.Join("/").Should().Be("07/08/1986");
            new[] { "1", "5" }.Join("234").Should().Be("12345");
        };

        It skips_nulls_and_blank_strings = () =>
        {
            new[] { "1", null, "2", "\n \r  ", "3", "" }.Join(" ").Should().Be("1 2 3");
            new[] { "ClassName", "", null, "\r\r\n", "MethodName" }.Join(".").Should().Be("ClassName.MethodName");
            new[] { "  ", "   ", " \n\r " }.Join("+").Should().Be("");
            new string[] { null, null, null }.Join("*").Should().Be("");
        };

        It uses_an_empty_string_as_default_separator = () =>
        {
            new[] { "1", "2", "3" }.Join().Should().Be("123");
            new[] { "07", "08", "1986" }.Join().Should().Be("07081986");
        };

        It supports_a_custom_separator_for_concatenation = () =>
        {
            new[] { "1", "2", "3" }.Join(".").Should().Be("1.2.3");
            new[] { "1", "2", "3" }.Join(" + ").Should().Be("1 + 2 + 3");
        };

        It considers_null_separator_as_an_empty_string = () =>
        {
            new[] { "1", "2", "3" }.Join(null).Should().Be("123");
            new[] { "07", "08", "1986" }.Join(null).Should().Be("07081986");
            new[] { "ClassName", "MethodName" }.Join(null).Should().Be("ClassNameMethodName");
        };

        It raises_an_exception_for_null_string_collection = () =>
        {
            IEnumerable<string> source = null;
            var exception = Catch.Exception(() => source.Join());
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It returns_an_empty_string_for_empty_string_collection = () =>
        {
            new string[0].Join().Should().Be("");
            new string[0].Join("+++").Should().Be("");
        };

        It returns_a_contained_string_value_from_one_element_string_collection = () =>
        {
            new[] { "one element" }.Join().Should().Be("one element");
            new[] { "TEST" }.Join("+").Should().Be("TEST");
        };
    }
}
