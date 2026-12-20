// Eithery: Eloquent Extensions
// Class StringExtensionsSpecs
// Contains unit tests/specs for StringExtensions class
//
using System;
using System.Globalization;
using Machine.Specifications;

namespace EloquentExtensions.Specs
{
    [Subject(typeof(StringExtensions))]
    public class StringExtensionsSpec
    {
        private const string STR_PARAM_NAME = "str";
        private const string TURKISH_CULTURE = "tr-TR";


        private static void ShouldBeNullArgumentError(Exception exception, string paramName)
        {
            exception.ShouldBeOfExactType<ArgumentNullException>();
            ((ArgumentNullException)exception).ParamName.ShouldEqual(paramName);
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


        class IsBlank
        {
            It should_be_true_for_blank_string = () =>
            {
                "".IsBlank().ShouldBeTrue();
                "   ".IsBlank().ShouldBeTrue();
                " \t\r\n  \n".IsBlank().ShouldBeTrue();
            };

            It should_be_false_for_non_blank_string = () =>
            {
                "Some string".IsBlank().ShouldBeFalse();
                ".".IsBlank().ShouldBeFalse();
            };

            It should_be_true_for_null_string = () =>
            {
                string str = null;
                str.IsBlank().ShouldBeTrue();
            };
        }


        class IsNotBlank
        {
            It should_be_true_for_non_blank_string = () =>
            {
                "Some string".IsNotBlank().ShouldBeTrue();
                ".".IsNotBlank().ShouldBeTrue();
            };

            It should_be_false_for_blank_string = () =>
            {
                "".IsNotBlank().ShouldBeFalse();
                "   ".IsNotBlank().ShouldBeFalse();
                " \t\r\n  \n".IsNotBlank().ShouldBeFalse();
            };

            It should_be_false_for_null_string = () =>
            {
                string str = null;
                str.IsNotBlank().ShouldBeFalse();
            };
        }


        class IsEmpty
        {
            It should_be_true_for_empty_string = () =>
            {
                "".IsEmpty().ShouldBeTrue();
                String.Empty.IsEmpty().ShouldBeTrue();
            };

            It should_be_false_for_non_empty_string = () =>
            {
                "Some string".IsEmpty().ShouldBeFalse();
                " ".IsEmpty().ShouldBeFalse();
                "\n".IsEmpty().ShouldBeFalse();
            };

            It should_be_true_for_null_string = () =>
            {
                string str = null;
                str.IsEmpty().ShouldBeTrue();
            };
        }


        class IsNotEmpty
        {
            It should_be_true_for_non_empty_string = () =>
            {
                "Some string".IsNotEmpty().ShouldBeTrue();
                " ".IsNotEmpty().ShouldBeTrue();
                "\n".IsNotEmpty().ShouldBeTrue();
            };

            It should_be_false_for_empty_string = () =>
            {
                "".IsNotEmpty().ShouldBeFalse();
                String.Empty.IsNotEmpty().ShouldBeFalse();
            };

            It should_be_false_for_null_string = () =>
            {
                string str = null;
                str.IsNotEmpty().ShouldBeFalse();
            };
        }


        class IsEquivalentOf
        {
            class When_strings_are_case_sensitive
            {
                class And_trimmed
                {
                    It considered_to_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("some string", ignoreCase: false).ShouldBeTrue();
                        "some string".IsEquivalentOf("\r\n some string \t ", ignoreCase: false).ShouldBeTrue();
                        "  a   ".IsEquivalentOf("a", ignoreCase: false).ShouldBeTrue();
                    };

                    It considered_to_not_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("Some string", ignoreCase: false).ShouldBeFalse();
                        "abba".IsEquivalentOf("ABBA", ignoreCase: false).ShouldBeFalse();
                        "  abba \r\n".IsEquivalentOf("ABBA", ignoreCase: false).ShouldBeFalse();
                        "ABBA".IsEquivalentOf("  abba \r\n", ignoreCase: false).ShouldBeFalse();
                    };
                }


                class And_not_trimmed
                {
                    It considered_to_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("some string", ignoreCase: false, trim: false).ShouldBeTrue();
                    };

                    It considered_to_not_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("\r\n some string \t ", ignoreCase: false, trim: false).ShouldBeFalse();
                        "  a   ".IsEquivalentOf("a", ignoreCase: false, trim: false).ShouldBeFalse();
                        "abba".IsEquivalentOf("ABBA", ignoreCase: false, trim: false).ShouldBeFalse();
                        "  abba \r\n".IsEquivalentOf("ABBA", ignoreCase: false, trim: false).ShouldBeFalse();
                        "ABBA".IsEquivalentOf("  abba \r\n", ignoreCase: false, trim: false).ShouldBeFalse();
                    };
                }
            }


            class When_strings_are_case_insensitive
            {
                class And_trimmed
                {
                    It considered_to_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("some string").ShouldBeTrue();
                        "some string".IsEquivalentOf("\r\n some string \t ").ShouldBeTrue();
                        "  a   ".IsEquivalentOf("a").ShouldBeTrue();
                        "abba".IsEquivalentOf("ABBA").ShouldBeTrue();
                        "  abba \r\n".IsEquivalentOf("ABBA").ShouldBeTrue();
                        "ABBA".IsEquivalentOf("  abba \r\n").ShouldBeTrue();
                    };

                    It considered_to_not_be_equivalent = () => "one".IsEquivalentOf("one.").ShouldBeFalse();
                }


                class And_not_trimmed
                {
                    It considered_to_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("some string", trim: false).ShouldBeTrue();
                        "abba".IsEquivalentOf("ABBA", trim: false).ShouldBeTrue();
                    };

                    It considered_to_not_be_equivalent = () =>
                    {
                        "some string".IsEquivalentOf("\r\n some string \t ", trim: false).ShouldBeFalse();
                        "  a   ".IsEquivalentOf("a", trim: false).ShouldBeFalse();
                        "  abba \r\n".IsEquivalentOf("ABBA", trim: false).ShouldBeFalse();
                        "ABBA".IsEquivalentOf("  abba \r\n", trim: false).ShouldBeFalse();
                    };
                }
            }


            class For_blank_and_null_strings
            {
                It considered_to_be_equivalent = () =>
                {
                    "".IsEquivalentOf("").ShouldBeTrue();
                    "".IsEquivalentOf(null).ShouldBeTrue();
                   "".IsEquivalentOf(null, trim: false).ShouldBeTrue();
                    "  \r\n".IsEquivalentOf("").ShouldBeTrue();
                    "".IsEquivalentOf(" \r\n ").ShouldBeTrue();
                    ((string)null).IsEquivalentOf("").ShouldBeTrue();
                    ((string)null).IsEquivalentOf("", trim: false).ShouldBeTrue();
                    ((string)null).IsEquivalentOf(" \n \r").ShouldBeTrue();
                    "  \r\n".IsEquivalentOf(null).ShouldBeTrue();
                    ((string)null).IsEquivalentOf(null).ShouldBeTrue();
                    ((string)null).IsEquivalentOf(null, trim: false).ShouldBeTrue();
                };

                It considered_to_not_be_equivalent = () =>
                {
                    "  \r\n".IsEquivalentOf("", trim: false).ShouldBeFalse();
                    "".IsEquivalentOf(" \r\n ", trim: false).ShouldBeFalse();
                    ((string)null).IsEquivalentOf(" \n \r", trim: false).ShouldBeFalse();
                    "  \r\n".IsEquivalentOf(null, trim: false).ShouldBeFalse();
                };
            }
        }


        class Words
        {
            It splits_a_string_to_words = () =>
            {
                const string str = "'Oh , you can't help that,'\r\n said the Cat: 'we're all mad here. I'm mad.";
                string[] words = { "Oh", "you", "can't", "help", "that", "said", "the", "Cat", "we're",
                    "all", "mad", "here", "I'm", "mad"};
                str.Words().ShouldEqual(words);

                "Barnes & Noble \t\n".Words().ShouldEqual(new []{ "Barnes", "Noble" });
            };

            It splits_strings_with_dashes = () =>
            {
                "two-word phrase".Words().ShouldEqual(new []{ "two-word", "phrase" });
                "two - word phrase".Words().ShouldEqual(new []{ "two", "word", "phrase" });
                "two- word phrase".Words().ShouldEqual(new []{ "two", "word", "phrase" });
            };

            It splits_string_with_underscores = () =>
            {
                "my_name_is_Gwen".Words().ShouldEqual(new []{ "my_name_is_Gwen" });
                "my_name _is _ Gwen".Words().ShouldEqual(new []{ "my_name", "_is", "_", "Gwen" });
            };

            It splits_strings_with_double_quotes = () =>
                "\"Quoted\" \"str\"ing\"".Words().ShouldEqual(new []{ "Quoted", "str\"ing" });

            It accepts_a_custom_regexp_pattern = () =>
            {
                "... --- ...".Words(@"[.\-]+").ShouldEqual(new []{ "...", "---", "..." });
                "ASA123fjjf456oJJJKD789".Words(@"\d+").ShouldEqual(new []{ "123", "456", "789" });
            };

            It returns_an_empty_collection_for_a_string_without_words = () => ",: \r\n -, .".Words().ShouldBeEmpty();

            It returns_an_empty_collection_for_a_blank_string = () =>
            {
                "".Words().ShouldBeEmpty();
                "   ".Words().ShouldBeEmpty();
                " \t  \r\n ".Words().ShouldBeEmpty();
            };

            It raises_an_exception_for_null_string = () =>
            {
                string str = null;
                var exception = Catch.Exception(() => str.Words());
                exception.ShouldBeOfExactType<ArgumentNullException>();
            };

            It raises_an_exception_for_null_regexp_pattern = () =>
            {
                var exception = Catch.Exception(() => "some string".Words(pattern: null));
                exception.ShouldBeOfExactType<ArgumentNullException>();
            };
        }


        class UpperFirst
        {
            It converts_the_first_character_to_upper_case = () =>
            {
                "gwen".UpperFirst().ShouldEqual("Gwen");
                "GWEN".UpperFirst().ShouldEqual("GWEN");
                "-value".UpperFirst().ShouldEqual("-value");
                "a1 b2".UpperFirst().ShouldEqual("A1 b2");
                "b2".UpperFirst().ShouldEqual("B2");
            };

            It converts_one_character_strings_to_uppercase = () =>
            {
                "a".UpperFirst().ShouldEqual("A");
                ".".UpperFirst().ShouldEqual(".");
            };

            It skips_an_empty_string = () =>
            {
                "".UpperFirst().ShouldEqual("");
                "   ".UpperFirst().ShouldEqual("   ");
            };

            It raises_an_exception_for_null_string = () =>
            {
                string str = null;
                var exception = Catch.Exception(() => str.UpperFirst());
                exception.ShouldBeOfExactType<ArgumentNullException>();
            };
        }


        class Capitalize
        {
            It converts_the_first_character_to_uppercase_and_remained_to_lowercase = () =>
            {
                "GWEN".Capitalize().ShouldEqual("Gwen");
                "gweN".Capitalize().ShouldEqual("Gwen");
                "gwen is the good CAT".Capitalize().ShouldEqual("Gwen is the good cat");
                "123".Capitalize().ShouldEqual("123");
                "a1 B2".Capitalize().ShouldEqual("A1 b2");
                "b2".Capitalize().ShouldEqual("B2");
            };

            It converts_one_character_strings_to_uppercase = () =>
            {
                "a".Capitalize().ShouldEqual("A");
                ".".Capitalize().ShouldEqual(".");
            };

            It skips_an_empty_string = () =>
            {
                "".Capitalize().ShouldEqual("");
                "   ".Capitalize().ShouldEqual("   ");
            };

            It raises_an_exception_for_null_string = () =>
            {
                string str = null;
                var exception = Catch.Exception(() => str.Capitalize());
                exception.ShouldBeOfExactType<ArgumentNullException>();
            };
        }


        class Camelize
        {
            It converts_strings_to_camel_case = () =>
            {
                "Foo Bar".Camelize().ShouldEqual("fooBar");
                "--foo--bar--".Camelize().ShouldEqual("fooBar");
                "--FOO--BAR--".Camelize().ShouldEqual("fooBar");
                "__foo__bar__".Camelize().ShouldEqual("fooBar");
                "__FOO__BAR__".Camelize().ShouldEqual("fooBar");
                "FooBar".Camelize().ShouldEqual("foobar");
                "once apon a time".Camelize().ShouldEqual("onceAponATime");
                "created_at".Camelize().ShouldEqual("createdAt");
                "A".Camelize().ShouldEqual("a");
                "fooBar".Camelize().ShouldEqual("foobar");
                "abba".Camelize().ShouldEqual("abba");
                "s".Camelize().ShouldEqual("s");
                "acuna\"matata".Camelize().ShouldEqual("acunaMatata");
                "O'Henry".Camelize().ShouldEqual("oHenry");
            };

            It skips_an_empty_string = () =>
            {
                "".Camelize().ShouldEqual("");
                "   ".Camelize().ShouldEqual("");
            };

            It raises_an_exception_for_null_string = () =>
            {
                string str = null;
                var exception = Catch.Exception(() => str.Camelize());
                exception.ShouldBeOfExactType<ArgumentNullException>();
            };
        }


        class Kebabize
        {
            It splits_words_at_separators = () =>
            {
                "Foo Bar".Kebabize().ShouldEqual("foo-bar");
                "foo bar".Kebabize().ShouldEqual("foo-bar");
                "FOO BAR".Kebabize().ShouldEqual("foo-bar");
                "--foo--bar--".Kebabize().ShouldEqual("foo-bar");
                "__FOO__BAR__".Kebabize().ShouldEqual("foo-bar");
                "foo_bar-baz".Kebabize().ShouldEqual("foo-bar-baz");
                "once upon a time".Kebabize().ShouldEqual("once-upon-a-time");
                "created_at".Kebabize().ShouldEqual("created-at");
                "A".Kebabize().ShouldEqual("a");
                "s".Kebabize().ShouldEqual("s");
                "abba".Kebabize().ShouldEqual("abba");
                "Barnes & Noble".Kebabize().ShouldEqual("barnes-noble");
                "acuna\"matata".Kebabize().ShouldEqual("acuna-matata");
            };


            It splits_words_at_case_boundaries = () =>
            {
                "fooBar".Kebabize().ShouldEqual("foo-bar");
                "FooBar".Kebabize().ShouldEqual("foo-bar");
                "XMLHttpRequest".Kebabize().ShouldEqual("xml-http-request");
                "HTMLParser".Kebabize().ShouldEqual("html-parser");
                "getHTTPResponse".Kebabize().ShouldEqual("get-http-response");
                "IPv6Address".Kebabize().ShouldEqual("i-pv6-address");
                "iOS".Kebabize().ShouldEqual("i-os");
                "URLs".Kebabize().ShouldEqual("ur-ls");
            };


            It joins_digits_with_surrounding_letters = () =>
            {
                "version2".Kebabize().ShouldEqual("version2");
                "foo2bar".Kebabize().ShouldEqual("foo2bar");
                "123abc".Kebabize().ShouldEqual("123abc");
                "Item2Name".Kebabize().ShouldEqual("item2-name");
                "ABC123Def".Kebabize().ShouldEqual("abc123-def");
                "A1B2".Kebabize().ShouldEqual("a1-b2");
                "a1 b2".Kebabize().ShouldEqual("a1-b2");
            };


            It removes_apostrophes = () =>
            {
                "can't stop".Kebabize().ShouldEqual("cant-stop");
                "can\u2019t stop".Kebabize().ShouldEqual("cant-stop");
                "DON'T".Kebabize().ShouldEqual("dont");
                "I'm".Kebabize().ShouldEqual("im");
                "O'Henry".Kebabize().ShouldEqual("ohenry");
                "O'HenryJames".Kebabize().ShouldEqual("ohenry-james");
                "McDonald's".Kebabize().ShouldEqual("mc-donalds");
                "AB'c".Kebabize().ShouldEqual("abc");
                "'hello' world".Kebabize().ShouldEqual("hello-world");
                "rock 'n' roll".Kebabize().ShouldEqual("rock-n-roll");
            };


            It handles_unicode_letters_digits_and_marks = () =>
            {
                "café au lait".Kebabize().ShouldEqual("café-au-lait");
                "ÉcoleNormale".Kebabize().ShouldEqual("école-normale");
                "ÜBERGröße".Kebabize().ShouldEqual("über-größe");
                "Straße Nummer5".Kebabize().ShouldEqual("straße-nummer5");
                "ПриветМир".Kebabize().ShouldEqual("привет-мир");
                "日本語テキスト".Kebabize().ShouldEqual("日本語テキスト");
                "Item\u0663Name".Kebabize().ShouldEqual("item\u0663-name");
                "Cafe\u0301Noir".Kebabize().ShouldEqual("cafe\u0301-noir");
                "ABE\u0301c".Kebabize().ShouldEqual("ab-e\u0301c");
                "नमस्ते दुनिया".Kebabize().ShouldEqual("नमस्ते-दुनिया");
            };


            It returns_an_empty_string_for_a_string_without_words = () =>
            {
                "".Kebabize().ShouldEqual("");
                "   ".Kebabize().ShouldEqual("");
                " \t\r\n ".Kebabize().ShouldEqual("");
                "--__ .".Kebabize().ShouldEqual("");
                "'".Kebabize().ShouldEqual("");
            };


            It does_not_depend_on_the_current_culture = () =>
                InCulture(TURKISH_CULTURE, () => "TITLE".Kebabize().ShouldEqual("title"));


            It raises_an_exception_for_null_string = () =>
            {
                string str = null;
                var exception = Catch.Exception(() => str.Kebabize());
                ShouldBeNullArgumentError(exception, STR_PARAM_NAME);
            };
        }


        class Snakeize
        {
            It splits_words_at_separators = () =>
            {
                "Foo Bar".Snakeize().ShouldEqual("foo_bar");
                "foo bar".Snakeize().ShouldEqual("foo_bar");
                "FOO BAR".Snakeize().ShouldEqual("foo_bar");
                "--foo--bar--".Snakeize().ShouldEqual("foo_bar");
                "__FOO__BAR__".Snakeize().ShouldEqual("foo_bar");
                "foo_bar-baz".Snakeize().ShouldEqual("foo_bar_baz");
                "once upon a time".Snakeize().ShouldEqual("once_upon_a_time");
                "created_at".Snakeize().ShouldEqual("created_at");
                "A".Snakeize().ShouldEqual("a");
                "s".Snakeize().ShouldEqual("s");
                "abba".Snakeize().ShouldEqual("abba");
                "Barnes & Noble".Snakeize().ShouldEqual("barnes_noble");
                "acuna\"matata".Snakeize().ShouldEqual("acuna_matata");
            };


            It splits_words_at_case_boundaries = () =>
            {
                "fooBar".Snakeize().ShouldEqual("foo_bar");
                "FooBar".Snakeize().ShouldEqual("foo_bar");
                "XMLHttpRequest".Snakeize().ShouldEqual("xml_http_request");
                "HTMLParser".Snakeize().ShouldEqual("html_parser");
                "getHTTPResponse".Snakeize().ShouldEqual("get_http_response");
                "IPv6Address".Snakeize().ShouldEqual("i_pv6_address");
                "iOS".Snakeize().ShouldEqual("i_os");
                "URLs".Snakeize().ShouldEqual("ur_ls");
            };


            It joins_digits_with_surrounding_letters = () =>
            {
                "version2".Snakeize().ShouldEqual("version2");
                "foo2bar".Snakeize().ShouldEqual("foo2bar");
                "123abc".Snakeize().ShouldEqual("123abc");
                "Item2Name".Snakeize().ShouldEqual("item2_name");
                "ABC123Def".Snakeize().ShouldEqual("abc123_def");
                "A1B2".Snakeize().ShouldEqual("a1_b2");
                "a1 b2".Snakeize().ShouldEqual("a1_b2");
            };


            It removes_apostrophes = () =>
            {
                "can't stop".Snakeize().ShouldEqual("cant_stop");
                "can\u2019t stop".Snakeize().ShouldEqual("cant_stop");
                "DON'T".Snakeize().ShouldEqual("dont");
                "I'm".Snakeize().ShouldEqual("im");
                "O'Henry".Snakeize().ShouldEqual("ohenry");
                "O'HenryJames".Snakeize().ShouldEqual("ohenry_james");
                "McDonald's".Snakeize().ShouldEqual("mc_donalds");
                "AB'c".Snakeize().ShouldEqual("abc");
                "'hello' world".Snakeize().ShouldEqual("hello_world");
                "rock 'n' roll".Snakeize().ShouldEqual("rock_n_roll");
            };


            It handles_unicode_letters_digits_and_marks = () =>
            {
                "café au lait".Snakeize().ShouldEqual("café_au_lait");
                "ÉcoleNormale".Snakeize().ShouldEqual("école_normale");
                "ÜBERGröße".Snakeize().ShouldEqual("über_größe");
                "Straße Nummer5".Snakeize().ShouldEqual("straße_nummer5");
                "ПриветМир".Snakeize().ShouldEqual("привет_мир");
                "日本語テキスト".Snakeize().ShouldEqual("日本語テキスト");
                "Item\u0663Name".Snakeize().ShouldEqual("item\u0663_name");
                "Cafe\u0301Noir".Snakeize().ShouldEqual("cafe\u0301_noir");
                "ABE\u0301c".Snakeize().ShouldEqual("ab_e\u0301c");
                "नमस्ते दुनिया".Snakeize().ShouldEqual("नमस्ते_दुनिया");
            };


            It returns_an_empty_string_for_a_string_without_words = () =>
            {
                "".Snakeize().ShouldEqual("");
                "   ".Snakeize().ShouldEqual("");
                " \t\r\n ".Snakeize().ShouldEqual("");
                "--__ .".Snakeize().ShouldEqual("");
                "'".Snakeize().ShouldEqual("");
            };


            It does_not_depend_on_the_current_culture = () =>
                InCulture(TURKISH_CULTURE, () => "TITLE".Snakeize().ShouldEqual("title"));


            It raises_an_exception_for_null_string = () =>
            {
                string str = null;
                var exception = Catch.Exception(() => str.Snakeize());
                ShouldBeNullArgumentError(exception, STR_PARAM_NAME);
            };
        }
    }
}
