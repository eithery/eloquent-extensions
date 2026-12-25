namespace EloquentExtensions;


public static class Guard
{
    public static void NotBlank(string value, string argumentName, string exceptionMessage = null)
    {
        ArgumentNullException.ThrowIfNull(value, argumentName);
        if (value.IsBlank())
        {
            var message = exceptionMessage ?? "Value cannot be a blank string.";
            throw new ArgumentException(message, argumentName);
        }
    }
}
