namespace EloquentExtensions.Tests;


public class DateTimeExtensionsSpec
{
    public class ToShortDateString
    {
        private readonly DateTime? date;


        public ToShortDateString() => this.date = new DateTime(1953, 3, 24);


        [Fact]
        public void It_returns_a_date_string_representation() =>
            this.date.ToShortDateString().Should().Be(new DateTime(1953, 3, 24).ToShortDateString());


        [Fact]
        public void It_returns_an_empty_string_when_the_given_date_is_null()
        {
            DateTime? nullDate = null;
            nullDate.ToShortDateString().Should().BeEmpty();
            nullDate.ToShortDateString(invariantCulture: true).Should().BeEmpty();
            nullDate.ToShortDateString(invariantCulture: false).Should().BeEmpty();
        }


        [Fact]
        public void It_supports_invariant_culture_for_date_string_representation() =>
            this.date.ToShortDateString(invariantCulture: true).Should().Be("03/24/1953");


        [Fact]
        public void It_supports_current_culture_for_date_sting_representation()
        {
            var thread = Thread.CurrentThread;
            var currentCulture = thread.CurrentCulture;
            thread.CurrentCulture = new CultureInfo("ru-RU");
            this.date.ToShortDateString(invariantCulture: false).Should().Be(this.date.Value.ToString("d"));
            thread.CurrentCulture = currentCulture;
        }
    }


    public class Age
    {
        [Fact]
        public void It_returns_age_in_years_between_the_current_and_given_dates()
        {
            var from = DateTime.Today - TimeSpan.FromDays(365 * 10 + 2);
            from.Age().Should().Be(10);
            DateTime.Today.Age().Should().Be(0);
            (DateTime.Today - TimeSpan.FromDays(366)).Age().Should().Be(1);
        }


        [Fact]
        public void It_calculates_age_in_years_between_two_dates()
        {
            new DateTime(1937, 4, 12).Age(new DateTime(1937, 4, 13)).Should().Be(0);
            new DateTime(1937, 4, 12).Age(new DateTime(1938, 4, 12)).Should().Be(1);
            new DateTime(1937, 4, 12).Age(new DateTime(1938, 4, 11)).Should().Be(0);
            new DateTime(1937, 4, 12).Age(new DateTime(2019, 9, 9)).Should().Be(82);
        }


        [Fact]
        public void It_returns_zero_when_the_given_date_later_than_current_date() =>
            new DateTime(2050, 1, 12).Age().Should().Be(0);


        [Fact]
        public void It_returns_zero_when_the_start_date_greater_than_the_end_date() =>
            new DateTime(2050, 1, 12).Age(new DateTime(2010, 1, 12)).Should().Be(0);
    }
}
