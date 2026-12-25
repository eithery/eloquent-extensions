using System.Linq.Expressions;

namespace EloquentExtensions.Tests;


[Subject(typeof(ExpressionExtensions))]
public class ExpressionExtensionsSpec
{
    class GetPropertyName
    {
        It gets_a_property_name_from_an_expression = () =>
        {
            var customer = new Customer();
            Expression<Func<string>> personalManagerProperty = () => customer.PersonalManager;
            Expression<Func<int>> ageProperty = () => customer.Age;
            Expression<Func<bool?>> isFinraMemberProperty = () => customer.IsFinraMember;
            Expression<Func<Address>> addressProperty = () => customer.Address;
            Expression<Func<ActivationMode>> activationModeProperty = () => customer.ActivationMode;

            personalManagerProperty.GetPropertyName().Should().Be("PersonalManager");
            ageProperty.GetPropertyName().Should().Be("Age");
            isFinraMemberProperty.GetPropertyName().Should().Be("IsFinraMember");
            addressProperty.GetPropertyName().Should().Be("Address");
            activationModeProperty.GetPropertyName().Should().Be("ActivationMode");
        };

        It raises_an_exception_for_null_expression = () =>
        {
            Expression<Func<string>> nullExpression = null;
            var exception = Catch.Exception(() => nullExpression.GetPropertyName());
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It raises_an_exception_for_not_member_access_expressions = () =>
        {
            Expression<Func<string>> notMemberExpression = () => "Some string";
            var exception = Catch.Exception(() => notMemberExpression.GetPropertyName());
            exception.Should().BeOfType<ArgumentException>();
            exception.Message.Should().Contain("The expression is not a property access expression");
        };


        It raises_an_exception_for_field_access_expressions = () =>
        {
            Expression<Func<string>> fieldExpression = () => new Customer().name;
            var exception = Catch.Exception(() => fieldExpression.GetPropertyName());
            exception.Should().BeOfType<ArgumentException>();
            exception.Message.Should().Contain("The expression is not a property access expression");
        };

        It raises_an_error_for_static_property_expressions = () =>
        {
            Expression<Func<int>> staticPropertyExpression = () => Customer.TotalCount;
            var exception = Catch.Exception(() => staticPropertyExpression.GetPropertyName());
            exception.Should().BeOfType<ArgumentException>();
            exception.Message.Should().Contain("The property expression should not be static");
        };
    }
}
