// Eithery: Eloquent Extensions
// Class DateTimeExtensions
// Contains extension methods for System.DateTime struct and Nullable<DateTime> class
//
using System;
using System.Globalization;

namespace EloquentExtensions
{
    public static class DateTimeExtensions
    {
        public static string ToShortDateString(this DateTime? date) => date?.ToShortDateString() ?? "";


        public static string ToShortDateString(this DateTime? date, bool invariantCulture)
        {
            var culture = invariantCulture ? DateTimeFormatInfo.InvariantInfo : DateTimeFormatInfo.CurrentInfo;
            return date?.ToString("d", culture) ?? "";
        }


        public static int Age(this DateTime from) => from.Age(DateTime.Today);


        public static int Age(this DateTime from, DateTime to)
        {
            if (from > to)
                return 0;
            var age = to.Year - from.Year;
            if (from > to.AddYears(-age))
                age--;
            return age;
        }
    }
}
