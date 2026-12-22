// Eithery: Eloquent Extensions
// Class StringExtensions
// Contains extension methods for System.String class
//
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace EloquentExtensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Determines whether the given string is blank
        /// </summary>
        /// <param name="str">A string value</param>
        /// <returns>True, if the given string is blank; otherwise, false</returns>
        public static bool IsBlank(this string str) => string.IsNullOrWhiteSpace(str);

        /// <summary>
        /// Determines whether the given string is not blank
        /// </summary>
        /// <param name="str">A string value</param>
        /// <returns>True, if the given string is not blank; otherwise, false</returns>
        public static bool IsNotBlank(this string str) => !str.IsBlank();

        /// <summary>
        /// Determines whether the given string is empty
        /// </summary>
        /// <param name="str">A string value</param>
        /// <returns>True, if the given string is empty; otherwise, false</returns>
        public static bool IsEmpty(this string str) => string.IsNullOrEmpty(str);

        /// <summary>
        /// Determines whether the given string is not empty
        /// </summary>
        /// <param name="str">A string value</param>
        /// <returns>True, if the given string is not empty; otherwise, false</returns>
        public static bool IsNotEmpty(this string str) => !str.IsEmpty();


        /// <summary>
        /// Determines whether the given string is equivalent of the specified string value
        /// </summary>
        /// <param name="str">A string value</param>
        /// <param name="value">Another string value to check equivalency</param>
        /// <param name="ignoreCase">Determines whether casing is ignored during equivalency check</param>
        /// <param name="trim">Determines whether both strings should be trimmed before equivalency check</param>
        /// <returns>True, if both strings are equivaleng within the specified context; otherwise, false</returns>
        public static bool IsEquivalentOf(this string str, string value, bool ignoreCase=true, bool trim=true)
        {
            if (str == null)
                return trim ? value.IsBlank() : string.IsNullOrEmpty(value);
            if (value == null)
                return trim ? str.IsBlank() : string.IsNullOrEmpty(str);
            if (trim)
            {
                str = str.Trim();
                value = value.Trim();
            }
            var comparisonType = ignoreCase ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture;
            return string.Compare(str, value, comparisonType) == 0;
        }


        /// <summary>
        /// Converts the first character of a string to upper case
        /// </summary>
        /// <param name="str">The string to convert</param>
        /// <returns>The converted string</returns>
        public static string UpperFirst(this string str)
        {
            Guard.NotNull(str, nameof(str));
            return str.Length > 0 ? str.Substring(0, 1).ToUpper() + str.Substring(1) : str;
        }


        /// <summary>
        /// Converts the first character of string to upper case and the remaining to lower case
        /// </summary>
        /// <param name="str">The string to capitalize</param>
        /// <returns>The capitalized string</returns>
        public static string Capitalize(this string str)
        {
            Guard.NotNull(str, nameof(str));
            return UpperFirst(str.ToLower());
        }


        /// <summary>
        /// Converts a string to camel case
        /// </summary>
        /// <param name="str">The string to convert</param>
        /// <returns>The camel cased string</returns>
        public static string Camelize(this string str)
        {
            var parts = str.Words(@"[A-Za-z\d]+").Select((word, index) =>
            {
                word = word.ToLower();
                return index > 0 ? word.UpperFirst() : word;
            });
            return string.Join("", parts);
        }


        /// <summary>
        /// Converts a string to kebab case
        /// </summary>
        /// <param name="str">The string to convert</param>
        /// <returns>The kebab cased string</returns>
        /// <remarks>
        /// Words are runs of Unicode letters, decimal digits and combining marks; every other character separates words,
        /// and runs of separators collapse. A new word also starts at an uppercase letter that follows a lowercase letter
        /// or a digit (<c>fooBar</c> gives <c>foo-bar</c>), or that ends a run of capitals before a lowercase letter
        /// (<c>XMLHttp</c> gives <c>xml-http</c>). Apostrophes (U+0027 and U+2019) are removed and never split words
        /// (<c>can't</c> gives <c>cant</c>). Words are lowercased with the invariant culture, so the result doesn't depend
        /// on the current culture. Acronyms are not recognized: <c>IPv6Address</c> gives <c>i-pv6-address</c> and
        /// <c>URLs</c> gives <c>ur-ls</c>. Letters outside the Basic Multilingual Plane are not supported.
        /// </remarks>
        public static string Kebabize(this string str) => ToDelimitedCase(str, '-');


        /// <summary>
        /// Converts a string to snake case
        /// </summary>
        /// <param name="str">The string to convert</param>
        /// <returns>The snake cased string</returns>
        /// <remarks>
        /// Words are runs of Unicode letters, decimal digits and combining marks; every other character separates words,
        /// and runs of separators collapse. A new word also starts at an uppercase letter that follows a lowercase letter
        /// or a digit (<c>fooBar</c> gives <c>foo_bar</c>), or that ends a run of capitals before a lowercase letter
        /// (<c>XMLHttp</c> gives <c>xml_http</c>). Apostrophes (U+0027 and U+2019) are removed and never split words
        /// (<c>can't</c> gives <c>cant</c>). Words are lowercased with the invariant culture, so the result doesn't depend
        /// on the current culture. Acronyms are not recognized: <c>IPv6Address</c> gives <c>i_pv6_address</c> and
        /// <c>URLs</c> gives <c>ur_ls</c>. Letters outside the Basic Multilingual Plane are not supported.
        /// </remarks>
        public static string Snakeize(this string str) => ToDelimitedCase(str, '_');


        /// <summary>
        /// Splits a string into an array of its words
        /// </summary>
        /// <param name="text">The string to split</param>
        /// <param name="pattern">Regexp pattern</param>
        /// <returns>The words of the given string</returns>
        public static IEnumerable<string> Words(this string str, string pattern=@"\w+[^\s]*\w+|\w+") =>
            Regex.Matches(str, pattern).OfType<Match>().Select(m => m.Value);


        private static string ToDelimitedCase(string str, char separator)
        {
            Guard.NotNull(str, nameof(str));
            var words = new List<string>();
            var word = new StringBuilder();
            char? previous = null;
            for (var i = 0; i < str.Length; i++)
            {
                var c = str[i];
                if (IsApostrophe(c))
                {
                    previous = null;
                    continue;
                }
                if (!IsWordCharacter(c))
                {
                    AddWord(words, word);
                    previous = null;
                    continue;
                }
                if (IsMark(c))
                {
                    word.Append(c);
                    continue;
                }
                if (previous.HasValue && StartsWord(previous.Value, c, NextNonMark(str, i)))
                    AddWord(words, word);
                word.Append(c);
                previous = c;
            }
            AddWord(words, word);
            return string.Join(separator.ToString(), words);
        }


        private static void AddWord(List<string> words, StringBuilder word)
        {
            if (word.Length == 0)
                return;
            words.Add(word.ToString().ToLowerInvariant());
            word.Clear();
        }


        private static bool StartsWord(char previous, char current, char? next) =>
            IsUpper(current) && (IsLower(previous) || IsDigit(previous) ||
                IsUpper(previous) && next.HasValue && IsLower(next.Value));


        private static char? NextNonMark(string str, int index)
        {
            var i = index + 1;
            while (i < str.Length && IsMark(str[i]))
                i++;
            return i < str.Length && IsWordCharacter(str[i]) ? str[i] : (char?)null;
        }


        private static bool IsApostrophe(char c) => c == '\'' || c == '\u2019';
        private static bool IsWordCharacter(char c) => char.IsLetter(c) || IsDigit(c) || IsMark(c);
        private static bool IsUpper(char c) => CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.UppercaseLetter;
        private static bool IsLower(char c) => CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.LowercaseLetter;
        private static bool IsDigit(char c) => CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.DecimalDigitNumber;


        private static bool IsMark(char c)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            return category == UnicodeCategory.NonSpacingMark || category == UnicodeCategory.SpacingCombiningMark ||
                category == UnicodeCategory.EnclosingMark;
        }
    }
}
