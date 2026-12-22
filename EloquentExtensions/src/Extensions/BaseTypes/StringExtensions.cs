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
        public static bool IsBlank(this string str) => string.IsNullOrWhiteSpace(str);

        public static bool IsNotBlank(this string str) => !str.IsBlank();

        public static bool IsEmpty(this string str) => string.IsNullOrEmpty(str);

        public static bool IsNotEmpty(this string str) => !str.IsEmpty();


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


        public static string UpperFirst(this string str)
        {
            Guard.NotNull(str, nameof(str));
            return str.Length > 0 ? str.Substring(0, 1).ToUpper() + str.Substring(1) : str;
        }


        public static string Capitalize(this string str)
        {
            Guard.NotNull(str, nameof(str));
            return UpperFirst(str.ToLower());
        }


        public static string Camelize(this string str)
        {
            var parts = str.Words(@"[A-Za-z\d]+").Select((word, index) =>
            {
                word = word.ToLower();
                return index > 0 ? word.UpperFirst() : word;
            });
            return string.Join("", parts);
        }


        public static string Kebabize(this string str) => ToDelimitedCase(str, '-');


        public static string Snakeize(this string str) => ToDelimitedCase(str, '_');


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
