namespace EloquentExtensions.Tests;


public class StringExtensionsSpec
{
    private const string STR_PARAM_NAME = "str";
    private const string TURKISH_CULTURE = "tr-TR";


    private static void ShouldBeNullArgumentError(Exception exception, string paramName)
    {
        exception.Should().BeOfType<ArgumentNullException>();
        ((ArgumentNullException)exception).ParamName.Should().Be(paramName);
    }


    private static void InCulture(string cultureName, Action assert)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(cultureName);
        try
        {
            assert();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }


    public class IsBlank
    {
        [Fact]
        public void It_should_be_true_for_blank_string()
        {
            "".IsBlank().Should().BeTrue();
            "   ".IsBlank().Should().BeTrue();
            " \t\r\n  \n".IsBlank().Should().BeTrue();
        }


        [Fact]
        public void It_should_be_false_for_non_blank_string()
        {
            "Some string".IsBlank().Should().BeFalse();
            ".".IsBlank().Should().BeFalse();
        }


        [Fact]
        public void It_should_be_true_for_null_string()
        {
            string str = null;
            str.IsBlank().Should().BeTrue();
        }
    }


    public class IsNotBlank
    {
        [Fact]
        public void It_should_be_true_for_non_blank_string()
        {
            "Some string".IsNotBlank().Should().BeTrue();
            ".".IsNotBlank().Should().BeTrue();
        }


        [Fact]
        public void It_should_be_false_for_blank_string()
        {
            "".IsNotBlank().Should().BeFalse();
            "   ".IsNotBlank().Should().BeFalse();
            " \t\r\n  \n".IsNotBlank().Should().BeFalse();
        }


        [Fact]
        public void It_should_be_false_for_null_string()
        {
            string str = null;
            str.IsNotBlank().Should().BeFalse();
        }
    }


    public class IsEmpty
    {
        [Fact]
        public void It_should_be_true_for_empty_string()
        {
            "".IsEmpty().Should().BeTrue();
            string.Empty.IsEmpty().Should().BeTrue();
        }


        [Fact]
        public void It_should_be_false_for_non_empty_string()
        {
            "Some string".IsEmpty().Should().BeFalse();
            " ".IsEmpty().Should().BeFalse();
            "\n".IsEmpty().Should().BeFalse();
        }


        [Fact]
        public void It_should_be_true_for_null_string()
        {
            string str = null;
            str.IsEmpty().Should().BeTrue();
        }
    }


    public class IsNotEmpty
    {
        [Fact]
        public void It_should_be_true_for_non_empty_string()
        {
            "Some string".IsNotEmpty().Should().BeTrue();
            " ".IsNotEmpty().Should().BeTrue();
            "\n".IsNotEmpty().Should().BeTrue();
        }


        [Fact]
        public void It_should_be_false_for_empty_string()
        {
            "".IsNotEmpty().Should().BeFalse();
            string.Empty.IsNotEmpty().Should().BeFalse();
        }


        [Fact]
        public void It_should_be_false_for_null_string()
        {
            string str = null;
            str.IsNotEmpty().Should().BeFalse();
        }
    }


    public class IsEquivalentOf
    {
        public class When_strings_are_case_sensitive
        {
            public class And_trimmed
            {
                [Fact]
                public void It_considered_to_be_equivalent()
                {
                    "some string".IsEquivalentOf("some string", ignoreCase: false).Should().BeTrue();
                    "some string".IsEquivalentOf("\r\n some string \t ", ignoreCase: false).Should().BeTrue();
                    "  a   ".IsEquivalentOf("a", ignoreCase: false).Should().BeTrue();
                }


                [Fact]
                public void It_considered_to_not_be_equivalent()
                {
                    "some string".IsEquivalentOf("Some string", ignoreCase: false).Should().BeFalse();
                    "abba".IsEquivalentOf("ABBA", ignoreCase: false).Should().BeFalse();
                    "  abba \r\n".IsEquivalentOf("ABBA", ignoreCase: false).Should().BeFalse();
                    "ABBA".IsEquivalentOf("  abba \r\n", ignoreCase: false).Should().BeFalse();
                }
            }


            public class And_not_trimmed
            {
                [Fact]
                public void It_considered_to_be_equivalent() =>
                    "some string".IsEquivalentOf("some string", ignoreCase: false, trim: false).Should().BeTrue();


                [Fact]
                public void It_considered_to_not_be_equivalent()
                {
                    "some string".IsEquivalentOf("\r\n some string \t ", ignoreCase: false, trim: false).Should().BeFalse();
                    "  a   ".IsEquivalentOf("a", ignoreCase: false, trim: false).Should().BeFalse();
                    "abba".IsEquivalentOf("ABBA", ignoreCase: false, trim: false).Should().BeFalse();
                    "  abba \r\n".IsEquivalentOf("ABBA", ignoreCase: false, trim: false).Should().BeFalse();
                    "ABBA".IsEquivalentOf("  abba \r\n", ignoreCase: false, trim: false).Should().BeFalse();
                }
            }
        }


        public class When_strings_are_case_insensitive
        {
            public class And_trimmed
            {
                [Fact]
                public void It_considered_to_be_equivalent()
                {
                    "some string".IsEquivalentOf("some string").Should().BeTrue();
                    "some string".IsEquivalentOf("\r\n some string \t ").Should().BeTrue();
                    "  a   ".IsEquivalentOf("a").Should().BeTrue();
                    "abba".IsEquivalentOf("ABBA").Should().BeTrue();
                    "  abba \r\n".IsEquivalentOf("ABBA").Should().BeTrue();
                    "ABBA".IsEquivalentOf("  abba \r\n").Should().BeTrue();
                }


                [Fact]
                public void It_considered_to_not_be_equivalent() => "one".IsEquivalentOf("one.").Should().BeFalse();
            }


            public class And_not_trimmed
            {
                [Fact]
                public void It_considered_to_be_equivalent()
                {
                    "some string".IsEquivalentOf("some string", trim: false).Should().BeTrue();
                    "abba".IsEquivalentOf("ABBA", trim: false).Should().BeTrue();
                }


                [Fact]
                public void It_considered_to_not_be_equivalent()
                {
                    "some string".IsEquivalentOf("\r\n some string \t ", trim: false).Should().BeFalse();
                    "  a   ".IsEquivalentOf("a", trim: false).Should().BeFalse();
                    "  abba \r\n".IsEquivalentOf("ABBA", trim: false).Should().BeFalse();
                    "ABBA".IsEquivalentOf("  abba \r\n", trim: false).Should().BeFalse();
                }
            }
        }


        public class For_blank_and_null_strings
        {
            [Fact]
            public void It_considered_to_be_equivalent()
            {
                "".IsEquivalentOf("").Should().BeTrue();
                "".IsEquivalentOf(null).Should().BeTrue();
                "".IsEquivalentOf(null, trim: false).Should().BeTrue();
                "  \r\n".IsEquivalentOf("").Should().BeTrue();
                "".IsEquivalentOf(" \r\n ").Should().BeTrue();
                ((string)null).IsEquivalentOf("").Should().BeTrue();
                ((string)null).IsEquivalentOf("", trim: false).Should().BeTrue();
                ((string)null).IsEquivalentOf(" \n \r").Should().BeTrue();
                "  \r\n".IsEquivalentOf(null).Should().BeTrue();
                ((string)null).IsEquivalentOf(null).Should().BeTrue();
                ((string)null).IsEquivalentOf(null, trim: false).Should().BeTrue();
            }


            [Fact]
            public void It_considered_to_not_be_equivalent()
            {
                "  \r\n".IsEquivalentOf("", trim: false).Should().BeFalse();
                "".IsEquivalentOf(" \r\n ", trim: false).Should().BeFalse();
                ((string)null).IsEquivalentOf(" \n \r", trim: false).Should().BeFalse();
                "  \r\n".IsEquivalentOf(null, trim: false).Should().BeFalse();
            }
        }
    }


    public class Words
    {
        [Fact]
        public void It_splits_a_string_to_words()
        {
            const string str = "'Oh , you can't help that,'\r\n said the Cat: 'we're all mad here. I'm mad.";
            string[] words = ["Oh", "you", "can't", "help", "that", "said", "the", "Cat", "we're",
                "all", "mad", "here", "I'm", "mad"];
            str.Words().Should().Equal(words);

            "Barnes & Noble \t\n".Words().Should().Equal(["Barnes", "Noble"]);
        }


        [Fact]
        public void It_splits_strings_with_dashes()
        {
            "two-word phrase".Words().Should().Equal(["two-word", "phrase"]);
            "two - word phrase".Words().Should().Equal(["two", "word", "phrase"]);
            "two- word phrase".Words().Should().Equal(["two", "word", "phrase"]);
        }


        [Fact]
        public void It_splits_string_with_underscores()
        {
            "my_name_is_Gwen".Words().Should().Equal(["my_name_is_Gwen"]);
            "my_name _is _ Gwen".Words().Should().Equal(["my_name", "_is", "_", "Gwen"]);
        }


        [Fact]
        public void It_splits_strings_with_double_quotes() =>
            "\"Quoted\" \"str\"ing\"".Words().Should().Equal(["Quoted", "str\"ing"]);


        [Fact]
        public void It_accepts_a_custom_regexp_pattern()
        {
            "... --- ...".Words(@"[.\-]+").Should().Equal(["...", "---", "..."]);
            "ASA123fjjf456oJJJKD789".Words(@"\d+").Should().Equal(["123", "456", "789"]);
        }


        [Fact]
        public void It_returns_an_empty_collection_for_a_string_without_words() => ",: \r\n -, .".Words().Should().BeEmpty();


        [Fact]
        public void It_returns_an_empty_collection_for_a_blank_string()
        {
            "".Words().Should().BeEmpty();
            "   ".Words().Should().BeEmpty();
            " \t  \r\n ".Words().Should().BeEmpty();
        }


        [Fact]
        public void It_raises_an_exception_for_null_string()
        {
            string str = null;
            var exception = Record.Exception(() => str.Words());
            exception.Should().BeOfType<ArgumentNullException>();
        }


        [Fact]
        public void It_raises_an_exception_for_null_regexp_pattern()
        {
            var exception = Record.Exception(() => "some string".Words(pattern: null));
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    public class UpperFirst
    {
        [Fact]
        public void It_converts_the_first_character_to_upper_case()
        {
            "gwen".UpperFirst().Should().Be("Gwen");
            "GWEN".UpperFirst().Should().Be("GWEN");
            "-value".UpperFirst().Should().Be("-value");
            "a1 b2".UpperFirst().Should().Be("A1 b2");
            "b2".UpperFirst().Should().Be("B2");
        }


        [Fact]
        public void It_converts_one_character_strings_to_uppercase()
        {
            "a".UpperFirst().Should().Be("A");
            ".".UpperFirst().Should().Be(".");
        }


        [Fact]
        public void It_skips_an_empty_string()
        {
            "".UpperFirst().Should().Be("");
            "   ".UpperFirst().Should().Be("   ");
        }


        [Fact]
        public void It_raises_an_exception_for_null_string()
        {
            string str = null;
            var exception = Record.Exception(str.UpperFirst);
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    public class Capitalize
    {
        [Fact]
        public void It_converts_the_first_character_to_uppercase_and_remained_to_lowercase()
        {
            "GWEN".Capitalize().Should().Be("Gwen");
            "gweN".Capitalize().Should().Be("Gwen");
            "gwen is the good CAT".Capitalize().Should().Be("Gwen is the good cat");
            "123".Capitalize().Should().Be("123");
            "a1 B2".Capitalize().Should().Be("A1 b2");
            "b2".Capitalize().Should().Be("B2");
        }


        [Fact]
        public void It_converts_one_character_strings_to_uppercase()
        {
            "a".Capitalize().Should().Be("A");
            ".".Capitalize().Should().Be(".");
        }


        [Fact]
        public void It_skips_an_empty_string()
        {
            "".Capitalize().Should().Be("");
            "   ".Capitalize().Should().Be("   ");
        }


        [Fact]
        public void It_raises_an_exception_for_null_string()
        {
            string str = null;
            var exception = Record.Exception(str.Capitalize);
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    public class Camelize
    {
        [Fact]
        public void It_converts_strings_to_camel_case()
        {
            "Foo Bar".Camelize().Should().Be("fooBar");
            "--foo--bar--".Camelize().Should().Be("fooBar");
            "--FOO--BAR--".Camelize().Should().Be("fooBar");
            "__foo__bar__".Camelize().Should().Be("fooBar");
            "__FOO__BAR__".Camelize().Should().Be("fooBar");
            "FooBar".Camelize().Should().Be("foobar");
            "once apon a time".Camelize().Should().Be("onceAponATime");
            "created_at".Camelize().Should().Be("createdAt");
            "A".Camelize().Should().Be("a");
            "fooBar".Camelize().Should().Be("foobar");
            "abba".Camelize().Should().Be("abba");
            "s".Camelize().Should().Be("s");
            "acuna\"matata".Camelize().Should().Be("acunaMatata");
            "O'Henry".Camelize().Should().Be("oHenry");
        }


        [Fact]
        public void It_skips_an_empty_string()
        {
            "".Camelize().Should().Be("");
            "   ".Camelize().Should().Be("");
        }


        [Fact]
        public void It_raises_an_exception_for_null_string()
        {
            string str = null;
            var exception = Record.Exception(str.Camelize);
            exception.Should().BeOfType<ArgumentNullException>();
        }
    }


    public class Kebabize
    {
        [Fact]
        public void It_splits_words_at_separators()
        {
            "Foo Bar".Kebabize().Should().Be("foo-bar");
            "foo bar".Kebabize().Should().Be("foo-bar");
            "FOO BAR".Kebabize().Should().Be("foo-bar");
            "--foo--bar--".Kebabize().Should().Be("foo-bar");
            "__FOO__BAR__".Kebabize().Should().Be("foo-bar");
            "foo_bar-baz".Kebabize().Should().Be("foo-bar-baz");
            "once upon a time".Kebabize().Should().Be("once-upon-a-time");
            "created_at".Kebabize().Should().Be("created-at");
            "A".Kebabize().Should().Be("a");
            "s".Kebabize().Should().Be("s");
            "abba".Kebabize().Should().Be("abba");
            "Barnes & Noble".Kebabize().Should().Be("barnes-noble");
            "acuna\"matata".Kebabize().Should().Be("acuna-matata");
        }


        [Fact]
        public void It_splits_words_at_case_boundaries()
        {
            "fooBar".Kebabize().Should().Be("foo-bar");
            "FooBar".Kebabize().Should().Be("foo-bar");
            "XMLHttpRequest".Kebabize().Should().Be("xml-http-request");
            "HTMLParser".Kebabize().Should().Be("html-parser");
            "getHTTPResponse".Kebabize().Should().Be("get-http-response");
            "IPv6Address".Kebabize().Should().Be("i-pv6-address");
            "iOS".Kebabize().Should().Be("i-os");
            "URLs".Kebabize().Should().Be("ur-ls");
        }


        [Fact]
        public void It_joins_digits_with_surrounding_letters()
        {
            "version2".Kebabize().Should().Be("version2");
            "foo2bar".Kebabize().Should().Be("foo2bar");
            "123abc".Kebabize().Should().Be("123abc");
            "Item2Name".Kebabize().Should().Be("item2-name");
            "ABC123Def".Kebabize().Should().Be("abc123-def");
            "A1B2".Kebabize().Should().Be("a1-b2");
            "a1 b2".Kebabize().Should().Be("a1-b2");
        }


        [Fact]
        public void It_removes_apostrophes()
        {
            "can't stop".Kebabize().Should().Be("cant-stop");
            "can\u2019t stop".Kebabize().Should().Be("cant-stop");
            "DON'T".Kebabize().Should().Be("dont");
            "I'm".Kebabize().Should().Be("im");
            "O'Henry".Kebabize().Should().Be("ohenry");
            "O'HenryJames".Kebabize().Should().Be("ohenry-james");
            "McDonald's".Kebabize().Should().Be("mc-donalds");
            "AB'c".Kebabize().Should().Be("abc");
            "'hello' world".Kebabize().Should().Be("hello-world");
            "rock 'n' roll".Kebabize().Should().Be("rock-n-roll");
        }


        [Fact]
        public void It_handles_unicode_letters_digits_and_marks()
        {
            "café au lait".Kebabize().Should().Be("café-au-lait");
            "ÉcoleNormale".Kebabize().Should().Be("école-normale");
            "ÜBERGröße".Kebabize().Should().Be("über-größe");
            "Straße Nummer5".Kebabize().Should().Be("straße-nummer5");
            "ПриветМир".Kebabize().Should().Be("привет-мир");
            "日本語テキスト".Kebabize().Should().Be("日本語テキスト");
            "Item\u0663Name".Kebabize().Should().Be("item\u0663-name");
            "Cafe\u0301Noir".Kebabize().Should().Be("cafe\u0301-noir");
            "ABE\u0301c".Kebabize().Should().Be("ab-e\u0301c");
            "नमस्ते दुनिया".Kebabize().Should().Be("नमस्ते-दुनिया");
        }


        [Fact]
        public void It_returns_an_empty_string_for_a_string_without_words()
        {
            "".Kebabize().Should().Be("");
            "   ".Kebabize().Should().Be("");
            " \t\r\n ".Kebabize().Should().Be("");
            "--__ .".Kebabize().Should().Be("");
            "'".Kebabize().Should().Be("");
        }


        [Fact]
        public void It_does_not_depend_on_the_current_culture() =>
            InCulture(TURKISH_CULTURE, () => "TITLE".Kebabize().Should().Be("title"));


        [Fact]
        public void It_raises_an_exception_for_null_string()
        {
            string str = null;
            var exception = Record.Exception(str.Kebabize);
            ShouldBeNullArgumentError(exception, STR_PARAM_NAME);
        }
    }


    public class Snakeize
    {
        [Fact]
        public void It_splits_words_at_separators()
        {
            "Foo Bar".Snakeize().Should().Be("foo_bar");
            "foo bar".Snakeize().Should().Be("foo_bar");
            "FOO BAR".Snakeize().Should().Be("foo_bar");
            "--foo--bar--".Snakeize().Should().Be("foo_bar");
            "__FOO__BAR__".Snakeize().Should().Be("foo_bar");
            "foo_bar-baz".Snakeize().Should().Be("foo_bar_baz");
            "once upon a time".Snakeize().Should().Be("once_upon_a_time");
            "created_at".Snakeize().Should().Be("created_at");
            "A".Snakeize().Should().Be("a");
            "s".Snakeize().Should().Be("s");
            "abba".Snakeize().Should().Be("abba");
            "Barnes & Noble".Snakeize().Should().Be("barnes_noble");
            "acuna\"matata".Snakeize().Should().Be("acuna_matata");
        }


        [Fact]
        public void It_splits_words_at_case_boundaries()
        {
            "fooBar".Snakeize().Should().Be("foo_bar");
            "FooBar".Snakeize().Should().Be("foo_bar");
            "XMLHttpRequest".Snakeize().Should().Be("xml_http_request");
            "HTMLParser".Snakeize().Should().Be("html_parser");
            "getHTTPResponse".Snakeize().Should().Be("get_http_response");
            "IPv6Address".Snakeize().Should().Be("i_pv6_address");
            "iOS".Snakeize().Should().Be("i_os");
            "URLs".Snakeize().Should().Be("ur_ls");
        }


        [Fact]
        public void It_joins_digits_with_surrounding_letters()
        {
            "version2".Snakeize().Should().Be("version2");
            "foo2bar".Snakeize().Should().Be("foo2bar");
            "123abc".Snakeize().Should().Be("123abc");
            "Item2Name".Snakeize().Should().Be("item2_name");
            "ABC123Def".Snakeize().Should().Be("abc123_def");
            "A1B2".Snakeize().Should().Be("a1_b2");
            "a1 b2".Snakeize().Should().Be("a1_b2");
        }


        [Fact]
        public void It_removes_apostrophes()
        {
            "can't stop".Snakeize().Should().Be("cant_stop");
            "can\u2019t stop".Snakeize().Should().Be("cant_stop");
            "DON'T".Snakeize().Should().Be("dont");
            "I'm".Snakeize().Should().Be("im");
            "O'Henry".Snakeize().Should().Be("ohenry");
            "O'HenryJames".Snakeize().Should().Be("ohenry_james");
            "McDonald's".Snakeize().Should().Be("mc_donalds");
            "AB'c".Snakeize().Should().Be("abc");
            "'hello' world".Snakeize().Should().Be("hello_world");
            "rock 'n' roll".Snakeize().Should().Be("rock_n_roll");
        }


        [Fact]
        public void It_handles_unicode_letters_digits_and_marks()
        {
            "café au lait".Snakeize().Should().Be("café_au_lait");
            "ÉcoleNormale".Snakeize().Should().Be("école_normale");
            "ÜBERGröße".Snakeize().Should().Be("über_größe");
            "Straße Nummer5".Snakeize().Should().Be("straße_nummer5");
            "ПриветМир".Snakeize().Should().Be("привет_мир");
            "日本語テキスト".Snakeize().Should().Be("日本語テキスト");
            "Item\u0663Name".Snakeize().Should().Be("item\u0663_name");
            "Cafe\u0301Noir".Snakeize().Should().Be("cafe\u0301_noir");
            "ABE\u0301c".Snakeize().Should().Be("ab_e\u0301c");
            "नमस्ते दुनिया".Snakeize().Should().Be("नमस्ते_दुनिया");
        }


        [Fact]
        public void It_returns_an_empty_string_for_a_string_without_words()
        {
            "".Snakeize().Should().Be("");
            "   ".Snakeize().Should().Be("");
            " \t\r\n ".Snakeize().Should().Be("");
            "--__ .".Snakeize().Should().Be("");
            "'".Snakeize().Should().Be("");
        }


        [Fact]
        public void It_does_not_depend_on_the_current_culture() =>
            InCulture(TURKISH_CULTURE, () => "TITLE".Snakeize().Should().Be("title"));


        [Fact]
        public void It_raises_an_exception_for_null_string()
        {
            string str = null;
            var exception = Record.Exception(str.Snakeize);
            ShouldBeNullArgumentError(exception, STR_PARAM_NAME);
        }
    }
}
