using AwesomeAssertions;
using Soenneker.Tests.Unit;
using System;
using Soenneker.Utils.TimeZones;

namespace Soenneker.Extensions.DateTime.Month.Tests;

public class DateTimeMonthExtensionTests : UnitTest
{
    private readonly System.DateTime _utcNow;

    public DateTimeMonthExtensionTests()
    {
        _utcNow = System.DateTime.UtcNow;
    }

    [Test]
    public void Adjacent_month_ends_use_the_last_tick_of_the_target_period()
    {
        var value = new System.DateTime(2024, 2, 15, 12, 0, 0, DateTimeKind.Utc);
        value.ToEndOfPreviousMonth().Should().Be(new System.DateTime(2024, 2, 1).AddTicks(-1));
        value.ToEndOfNextMonth().Should().Be(new System.DateTime(2024, 4, 1).AddTicks(-1));
        value.ToEndOfNextMonth().Kind.Should().Be(DateTimeKind.Utc);
        System.DateTime.MaxValue.AddMonths(-1).ToEndOfNextMonth().Should().Be(System.DateTime.MaxValue);
    }

    [Test]
    public void ToStartOfMonth_should_return_expected()
    {
        System.DateTime result = _utcNow.ToStartOfMonth();
        result.Day.Should().Be(1);
        result.Hour.Should().Be(0);
    }

    [Test]
    public void ToStartOfNextMonth_should_return_expected()
    {
        System.DateTime result = _utcNow.ToStartOfNextMonth();
        result.Day.Should().Be(1);
        result.Hour.Should().Be(0);
    }

    [Test]
    public void ToStartOfMonth_kind_should_be_utc()
    {
        System.DateTime result = _utcNow.ToStartOfMonth();
        result.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Test]
    public void ToEndOfCurrentTzMonth_should_return_expected()
    {
        System.DateTime result = _utcNow.ToEndOfTzMonth(Tz.Eastern);
        System.DateTime converted = result.ToTz(Tz.Eastern);
        converted.Day.Should().BeGreaterThan(27);
        converted.Hour.Should().Be(23);
        converted.Minute.Should().Be(59);
        converted.Second.Should().Be(59);
    }

    [Test]
    public void ToEndOfPreviousTzMonth_should_return_expected()
    {
        System.DateTime result = _utcNow.ToEndOfPreviousTzMonth(Tz.Eastern);
        System.DateTime converted = result.ToTz(Tz.Eastern);
        converted.Day.Should().BeGreaterThan(27);
        converted.Hour.Should().Be(23);
        converted.Minute.Should().Be(59);
        converted.Second.Should().Be(59);
    }

    [Test]
    [Arguments("2023-08-15", "2023-08-01")]
    [Arguments("2023-02-28", "2023-02-01")]
    public void ToStartOfMonth_ReturnsFirstDayOfMonthAtMidnight(string testDate, string expectedDate)
    {
        // Arrange
        System.DateTime dateTime = System.DateTime.Parse(testDate);

        // Act
        System.DateTime result = dateTime.ToStartOfMonth();

        // Assert
        result.Should().Be(System.DateTime.Parse(expectedDate));
    }

    [Test]
    [Arguments("2023-03-01", "2023-03-31 23:59:59.9999999")]
    [Arguments("2023-02-15", "2023-02-28 23:59:59.9999999")] // Leap year not accounted
    public void ToEndOfMonth_ReturnsLastMomentOfMonth(string testDate, string expectedDate)
    {
        // Arrange
        System.DateTime dateTime = System.DateTime.Parse(testDate);

        // Act
        System.DateTime result = dateTime.ToEndOfMonth();

        // Assert
        result.Should().BeCloseTo(System.DateTime.Parse(expectedDate), TimeSpan.FromMilliseconds(1));
    }

    [Test]
    [Arguments("2023-03-15", "2023-04-01")]
    [Arguments("2023-12-31", "2024-01-01")]
    public void ToStartOfNextMonth_ReturnsFirstDayOfNextMonthAtMidnight(string testDate, string expectedDate)
    {
        // Arrange
        System.DateTime dateTime = System.DateTime.Parse(testDate);

        // Act
        System.DateTime result = dateTime.ToStartOfNextMonth();

        // Assert
        result.Should().Be(System.DateTime.Parse(expectedDate));
    }

    [Test]
    [Arguments("2023-03-15", "2023-02-01")]
    [Arguments("2023-01-01", "2022-12-01")]
    public void ToStartOfPreviousMonth_ReturnsFirstDayOfPreviousMonthAtMidnight(string testDate, string expectedDate)
    {
        // Arrange
        System.DateTime dateTime = System.DateTime.Parse(testDate);

        // Act
        System.DateTime result = dateTime.ToStartOfPreviousMonth();

        // Assert
        result.Should().Be(System.DateTime.Parse(expectedDate));
    }

    [Test]
    public void ToEndOfMonth_Should_HandleLeapYearFebruary()
    {
        // Arrange
        var leapYearDate = new System.DateTime(2024, 2, 14); // February 14, 2024 - a leap year
        var expected = new System.DateTime(2024, 2, 29, 23, 59, 59, 999); // Expected: February 29, 2024, the last moment of the day

        // Act
        System.DateTime result = leapYearDate.ToEndOfMonth();

        // Assert
        result.Should().BeCloseTo(expected, precision: TimeSpan.FromMilliseconds(1));
    }

    [Test]
    public void ToStartOfNextMonth_Should_HandleDecemberToJanuaryTransition()
    {
        // Arrange
        var dateTime = new System.DateTime(2023, 12, 31); // December 31, 2023
        var expected = new System.DateTime(2024, 1, 1, 0, 0, 0); // Expected: January 1, 2024, at midnight

        // Act
        System.DateTime result = dateTime.ToStartOfNextMonth();

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void ToStartOfPreviousMonth_Should_HandleJanuaryToDecemberTransition()
    {
        // Arrange
        var dateTime = new System.DateTime(2023, 1, 15); // January 15, 2023
        var expected = new System.DateTime(2022, 12, 1, 0, 0, 0); // Expected: December 1, 2022, at midnight

        // Act
        System.DateTime result = dateTime.ToStartOfPreviousMonth();

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void ToStartOfTzMonth_Should_HandleDstSpringForward()
    {
        // Arrange
        var dateTime = new System.DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc); // DST starts in March for many regions

        System.DateTime expected = new System.DateTime(2023, 3, 1, 0, 0,0, 0, 0).ToUtc(Tz.Eastern);

        // Act
        System.DateTime result = dateTime.ToStartOfTzMonth(Tz.Eastern);

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void ToEndOfTzMonth_Should_HandleDstFallBack()
    {
        // Arrange
        var dateTime = new System.DateTime(2023, 11, 2, 0, 0, 0, DateTimeKind.Utc); // DST ends in November for many regions

        System.DateTime expected = new System.DateTime(2023, 11, 30, 23, 59, 59, 999).ToUtc(Tz.Eastern);

        // Act
        System.DateTime result = dateTime.ToEndOfTzMonth(Tz.Eastern);

        // Assert
        result.Should().BeCloseTo(expected, precision: TimeSpan.FromMilliseconds(1));
    }

    [Test]
    public void ToStartOfNextTzMonth_Should_HandleDstSpringForward()
    {
        // Arrange
        var dateTime = new System.DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc); // DST starts in March for many regions

        System.DateTime expected = new System.DateTime(2023, 4, 1, 0, 0, 0, 0, 0).ToUtc(Tz.Eastern);

        // Act
        System.DateTime result = dateTime.ToStartOfNextTzMonth(Tz.Eastern);

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void ToStartOfPreviousTzMonth_Should_HandleDstSpringForward()
    {
        // Arrange
        var dateTime = new System.DateTime(2023, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc); // DST starts in March for many regions

        System.DateTime expected = new System.DateTime(2023, 3, 1, 0, 0, 0, 0, 0).ToUtc(Tz.Eastern);

        // Act
        System.DateTime result = dateTime.ToStartOfPreviousTzMonth(Tz.Eastern);

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void Boundary_cache_distinguishes_zones_with_the_same_id()
    {
        var instant = new System.DateTime(2024, 1, 1, 12, 0, 0, System.DateTimeKind.Utc);
        var first = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(1), "Test", "Test");
        var second = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(2), "Test", "Test");

        foreach (var zone in new[] { first, first, second, second, first })
        {
            var result = instant.ToStartOfTzMonth(zone);
            var midnight = new System.DateTime(2024, 1, 1);
            if (result.Ticks != midnight.Ticks - zone.BaseUtcOffset.Ticks || result.Kind != System.DateTimeKind.Utc)
                throw new System.InvalidOperationException("Incorrect UTC boundary for the supplied zone.");
        }
    }
}
