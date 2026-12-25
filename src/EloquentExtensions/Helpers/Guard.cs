namespace EloquentExtensions;


public static class Guard
{
    public static void NotBlank(string? argumentValue, string argumentName, string? errorMessage = null)
    {
        if (argumentValue is null)
        {
            if (errorMessage is null)
                throw new ArgumentNullException(argumentName);
            throw new ArgumentNullException(argumentName, errorMessage);
        }
        if (argumentValue.IsBlank())
        {
            var message = errorMessage ?? "Value cannot be a blank string.";
            throw new ArgumentException(message, argumentName);
        }
    }
}
