// Eithery: Eloquent Extensions
// Class BooleanExtensions
// Contains extension methods for System.Boolean struct and Nullable<bool> class
//
namespace EloquentExtensions
{
    public static class BooleanExtensions
    {
        public static string ToYesNo(this bool value) => value ? YES : NO;

        public static string ToYesNo(this bool? value, string nullValue="") =>
            value.HasValue ? value.Value.ToYesNo() : nullValue;

        public static int ToOneZero(this bool value) => value ? 1 : 0;

        public static int? ToOneZero(this bool? value, int? nullValue=null) =>
            value.HasValue ? value.Value.ToOneZero() : nullValue;


        private const string YES = "yes";

        private const string NO = "no";
    }
}
