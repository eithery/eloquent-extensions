// Eithery: Eloquent Extensions
// Class Guard
// Performs some checks of method arguments
//
using System;

namespace EloquentExtensions
{
    public static class Guard
    {
        public static void NotNull<T>(T argumentValue, string argumentName, string exceptionMessage=null)
        {
            if (argumentValue == null)
            {
                if (exceptionMessage.IsBlank())
                    throw new ArgumentNullException(argumentName);
                else
                    throw new ArgumentNullException(argumentName, exceptionMessage);
            }
        }


        public static void NotBlank(string value, string argumentName, string exceptionMessage=null)
        {
            NotNull<string>(value, argumentName, exceptionMessage);
            if (value.IsBlank())
            {
                var message = exceptionMessage ?? "Value cannot be a blank string.";
                throw new ArgumentException(message, argumentName);
            }
        }
    }
}
