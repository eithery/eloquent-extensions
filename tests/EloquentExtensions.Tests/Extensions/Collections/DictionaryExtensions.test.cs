namespace EloquentExtensions.Tests;


public class DictionaryExtensionsSpec
{
    public class Merge
    {
        [Fact]
        public void It_adds_values_missing_in_the_original_dictionary()
        {
            var result = OriginalDict.Merge(new Dictionary<string, string>
            {
                { "three", "value3" },
                { "four", "value4" }
            });

            result.Count.Should().Be(4);
            result["one"].Should().Be("value1");
            result["four"].Should().Be("value4");
        }


        [Fact]
        public void It_overrides_values_existing_in_the_original_dictionary()
        {
            var result = OriginalDict.Merge(new Dictionary<string, string>
            {
                { "one", "1" },
                { "two", "2" }
            });

            result.Count.Should().Be(2);
            result["one"].Should().Be("1");
            result["two"].Should().Be("2");
        }


        [Fact]
        public void It_can_merge_multiple_dictionaries()
        {
            var result = OriginalDict.Merge(
                new Dictionary<string, string>
                {
                    { "two", "2" },
                    { "three", "3" }
                },
                new Dictionary<string, string>
                {
                    { "four", "4" },
                    { "five", "5" }
                }
            );

            result.Count.Should().Be(5);
            result["one"].Should().Be("value1");
            result["two"].Should().Be("2");
            result["five"].Should().Be("5");
        }


        [Fact]
        public void It_returns_the_original_dictionary_with_all_merged_values()
        {
            var dict = new Dictionary<string, string>();
            var result = dict.Merge(new Dictionary<string, string>
            {
                { "one", "1" },
                { "two", "2" }
            });

            result.Should().BeSameAs(dict);
            result["one"].Should().Be("1");
            dict["one"].Should().Be("1");
        }


        [Fact]
        public void It_raises_an_exception_for_null_dictionary()
        {
            IDictionary<string, string> dict = null;
            var exception = Record.Exception(() => dict.Merge(OriginalDict));
            exception.Should().BeOfType<ArgumentNullException>();
        }


        [Fact]
        public void It_raises_an_exception_for_null_argument()
        {
            var exception = Record.Exception(() => OriginalDict.Merge(null));
            exception.Should().BeOfType<ArgumentNullException>();
        }


        [Fact]
        public void It_raises_an_exception_for_null_dictionary_to_merge()
        {
            var dict = OriginalDict;
            var overrides = new Dictionary<string, string> { { "one", "1" } };
            var exception = Record.Exception(() => dict.Merge(overrides, null));
            exception.Should().BeOfType<ArgumentNullException>();
            dict.Should().Equal(OriginalDict, (actual, expected) => actual.Equals(expected));
        }


        [Fact]
        public void It_do_nothing_when_no_arguments_specified()
        {
            var result = OriginalDict.Merge();
            result.Count.Should().Be(2);
            result["one"].Should().Be("value1");
        }


        private static IDictionary<string, string> OriginalDict => new Dictionary<string, string>
        {
            { "one", "value1" },
            { "two", "value2" }
        };
    }
}
