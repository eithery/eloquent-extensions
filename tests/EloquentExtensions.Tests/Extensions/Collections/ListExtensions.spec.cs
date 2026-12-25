using System.Collections.ObjectModel;

namespace EloquentExtensions.Tests;


[Subject(typeof(ListExtensions))]
public class ListExtensionsSpec
{
    private const string ITEMS_PARAM_NAME = "items";
    private const IEnumerable<int> NULL_ITEMS = null;


    private static void ShouldBeNullArgumentError(Exception exception, string paramName)
    {
        exception.Should().BeOfType<ArgumentNullException>();
        ((ArgumentNullException)exception).ParamName.Should().Be(paramName);
    }


    class AddRange_Enumerable
    {
        It adds_a_collection_to_a_list = () =>
        {
            IList<int> list = new List<int>();
            list.AddRange(new List<int> { 10, 20, 30, 40 });
            list.Should().Contain([10, 20, 30, 40]);
            list.Count.Should().Be(4);
        };

        It raises_an_exception_for_null_list = () =>
        {
            IList<int> list = null;
            var exception = Catch.Exception(() => list.AddRange(new List<int>()));
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It should_not_add_items_from_empty_collection = () =>
        {
            IList<int> list = new List<int>();
            list.AddRange(new List<int>());
            list.Should().BeEmpty();
        };

        It raises_an_exception_for_null_argument = () =>
        {
            IList<int> list = [];
            var exception = Catch.Exception(() => list.AddRange(NULL_ITEMS));
            ShouldBeNullArgumentError(exception, ITEMS_PARAM_NAME);
        };

        It adds_a_collection_to_a_collection = () =>
        {
            var items = new[] { 10, 20 };
            IList<int> list = new Collection<int>();
            list.AddRange((IEnumerable<int>)items);
            list.Should().Equal(items);
        };

        It raises_an_exception_for_null_argument_on_a_collection = () =>
        {
            const int item = 10;
            IList<int> list = new Collection<int> { item };
            var exception = Catch.Exception(() => list.AddRange(NULL_ITEMS));
            ShouldBeNullArgumentError(exception, ITEMS_PARAM_NAME);
            list.Should().Equal(item);
        };

        It reports_the_null_list_before_the_null_argument = () =>
        {
            IList<int> list = null;
            var exception = Catch.Exception(() => list.AddRange(NULL_ITEMS));
            ShouldBeNullArgumentError(exception, "list");
        };
    }


    class AddRange_Params
    {
        It adds_items_to_a_list = () =>
        {
            IList<int> list = new List<int>();
            list.AddRange(10, 20, 30, 40);
            list.Should().Contain([10, 20, 30, 40]);
            list.Count.Should().Be(4);
        };

        It adds_one_item_to_a_list = () =>
        {
            IList<int> list = new List<int>();
            list.AddRange(10);
            list.Should().Contain(10);
            list.Count.Should().Be(1);
        };

        It adds_null_items_to_a_list = () =>
        {
            IList<string> list = new List<string>();
            list.AddRange(null, null, null);
            foreach (var item in list)
                item.Should().BeNull();
            list.Count.Should().Be(3);
        };

        It raises_an_exception_for_null_list = () =>
        {
            IList<int> list = null;
            var exception = Catch.Exception(() => list.AddRange(1, 2, 3, 4));
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It should_raise_an_exception_for_null_argument = () =>
        {
            IList<int> list = [];
            var exception = Catch.Exception(() => list.AddRange(null));
            ShouldBeNullArgumentError(exception, ITEMS_PARAM_NAME);

            IList<string> strList = [];
            exception = Catch.Exception(() => strList.AddRange(null));
            ShouldBeNullArgumentError(exception, ITEMS_PARAM_NAME);
        };

        It raises_an_exception_for_null_argument_on_a_collection = () =>
        {
            IList<int> list = new Collection<int>();
            var exception = Catch.Exception(() => list.AddRange(null));
            ShouldBeNullArgumentError(exception, ITEMS_PARAM_NAME);

            IList<string> strList = new Collection<string>();
            exception = Catch.Exception(() => strList.AddRange(null));
            ShouldBeNullArgumentError(exception, ITEMS_PARAM_NAME);
        };

        It does_nothing_calling_without_arguments = () =>
        {
            IList<int> list = [];
            list.AddRange();
            list.Should().BeEmpty();
        };
    }


    class AddIf
    {
        It adds_an_element_to_the_list_when_predicate_is_true = () =>
        {
            var intList = new List<int> { 1, 2, 3, 4 };
            var added = intList.AddIf(5, (list, el) => !list.Contains(el));
            added.Should().BeTrue();
            intList.Should().Contain(5);
            intList.Count.Should().Be(5);

            var strList = new List<string> { "one", "two" };
            added = strList.AddIf("three", (list, el) => list.Count < 3);
            added.Should().BeTrue();
            strList.Should().Contain("three");
            strList.Count.Should().Be(3);
        };

        It does_not_add_an_element_when_predicate_is_false = () =>
        {
            var intList = new List<int> { 1, 2, 3, 4 };
            var added = intList.AddIf(2, (list, el) => !list.Contains(el));
            added.Should().BeFalse();
            intList.Should().Contain(2);
            intList.Count.Should().Be(4);

            var strList = new List<string> { "one", "two" };
            added = strList.AddIf("three", (list, el) => list.Count < 2);
            added.Should().BeFalse();
            strList.Should().NotContain("three");
            strList.Count.Should().Be(2);
        };

        It raises_en_exception_for_null_list = () =>
        {
            List<int> list = null;
            var exception = Catch.Exception(() => list.AddIf(2, (l, el) => true));
            exception.Should().BeOfType<ArgumentNullException>();
        };

        It raises_an_exception_for_null_predicate = () =>
        {
            var list = new List<int> { 1, 2, 3 };
            var exception = Catch.Exception(() => list.AddIf(5, null));
            exception.Should().BeOfType<ArgumentNullException>();
        };
    }
}
