using System.Linq.Expressions;
using System.Reflection;

namespace EloquentExtensions;


public static class ExpressionExtensions
{
    public static string GetPropertyName<T>(this Expression<Func<T>> propertyExpression)
    {
        ArgumentNullException.ThrowIfNull(propertyExpression);

        if (propertyExpression.Body is not MemberExpression { Member: PropertyInfo propertyInfo })
            throw new ArgumentException("The expression is not a property access expression", nameof(propertyExpression));

        if (propertyInfo.IsStatic())
            throw new ArgumentException("The property expression should not be static", nameof(propertyExpression));

        return propertyInfo.Name;
    }
}
