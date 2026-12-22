using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.DateTime.Month;

/// <summary>
/// Provides a set of extension methods for the <see cref="System.DateTime"/> class to facilitate month-based operations.
/// </summary>
public static class DateTimeMonthExtension
{
    /// <summary>
    /// Adjusts the specified DateTime to the start of its current month.
    /// </summary>
    /// <param name="dateTime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the first day of the month of the original DateTime, at 00:00 hours.</returns>
    /// <remarks>
    /// Timezone information of the input DateTime is not modified or considered in the adjustment. The returned DateTime maintains the original DateTimeKind.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfMonth(this System.DateTime dateTime)
    {
        long ticks = dateTime.Date.Ticks - (dateTime.Day - 1) * System.TimeSpan.TicksPerDay;
        return new System.DateTime(ticks, dateTime.Kind);
    }

    /// <summary>
    /// Converts the specified date and time to the end of its month.
    /// </summary>
    /// <remarks>
    /// This method calculates the last moment of the month for the given date and time. 
    /// It is marked with the [Pure] attribute, indicating that the method does not modify any object state and that its return value depends solely on its input parameters.
    /// The method relies on a custom logic defined by `TrimEnd(DateTimePrecision.Month)`, which is assumed to adjust the date and time to the end of the current month.
    /// </remarks>
    /// <param name="dateTime">The date and time to convert.</param>
    /// <returns>A <see cref="System.DateTime"/> object representing the last moment of the specified month.</returns>
    [Pure]
    public static System.DateTime ToEndOfMonth(this System.DateTime dateTime)
    {
        return ShiftMonthStart(dateTime, 1).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified DateTime to the start of the next month.
    /// </summary>
    /// <param name="dateTime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the first day of the following month of the original DateTime, at 00:00 hours.</returns>
    /// <remarks>
    /// Timezone information of the input DateTime is not modified or considered in the adjustment. The returned DateTime maintains the original DateTimeKind.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfNextMonth(this System.DateTime dateTime)
    {
        return ShiftMonthStart(dateTime, 1);
    }

    /// <summary>
    /// Converts the specified date and time to the start of the previous month.
    /// </summary>
    /// <remarks>
    /// This method calculates the start of the month for the given date and time, then moves back to the first moment of the previous month.
    /// It is marked with the [Pure] attribute, indicating that the method does not modify any object state and that its return value depends solely on its input parameters.
    /// </remarks>
    /// <param name="dateTime">The date and time to convert.</param>
    /// <returns>A <see cref="System.DateTime"/> object representing the first moment of the previous month.</returns>
    /// <example>
    /// <code>
    /// DateTime now = DateTime.Now;
    /// DateTime startOfPreviousMonth = now.ToStartOfPreviousMonth();
    /// Console.WriteLine(startOfPreviousMonth);
    /// </code>
    /// This example shows how to get the start of the previous month from the current system date and time.
    /// </example>
    [Pure]
    public static System.DateTime ToStartOfPreviousMonth(this System.DateTime dateTime)
    {
        return ShiftMonthStart(dateTime, -1);
    }

    /// <summary>
    /// Converts the specified date and time to the end of the previous month.
    /// </summary>
    /// <param name="dateTime">The date and time to convert.</param>
    /// <returns>A <see cref="System.DateTime"/> object representing the last moment of the previous month.</returns>
    [Pure]
    public static System.DateTime ToEndOfPreviousMonth(this System.DateTime dateTime)
    {
        return dateTime.ToStartOfMonth().AddTicks(-1);
    }

    /// <summary>
    /// Converts the specified date and time to the end of the next month.
    /// </summary>
    /// <param name="dateTime">The date and time to convert.</param>
    /// <returns>A <see cref="System.DateTime"/> object representing the last moment of the next month.</returns>
    [Pure]
    public static System.DateTime ToEndOfNextMonth(this System.DateTime dateTime)
    {
        // The following month may lie beyond DateTime.MaxValue.
        // The last representable period can end without a representable following midnight.
        if (dateTime.Year != 9999)
            return ShiftMonthStart(dateTime, 2).AddTicks(-1);

        System.DateTime lastMonth = dateTime.ToStartOfNextMonth();
        int days = System.DateTime.DaysInMonth(lastMonth.Year, lastMonth.Month);
        return lastMonth.AddTicks(days * System.TimeSpan.TicksPerDay - 1);
    }

    /// <summary>
    /// Converts the specified UTC DateTime to a specific timezone, then adjusts it to the start of the current month in that timezone, and converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The target timezone information.</param>
    /// <returns>A new DateTime instance in UTC, representing the start of the current month in the specified timezone.</returns>
    /// <remarks>
    /// This method is useful for aligning UTC dates with local times in specific timezones, particularly for the beginning of the month calculations.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfTzMonth(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzMonth(utcNow, tzInfo, 0);
    }

    /// <summary>
    /// Adjusts the specified UTC DateTime to the very last moment of the current month according to a specific timezone, and then converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The target timezone information.</param>
    /// <returns>A new DateTime instance in UTC, representing the last moment of the current month in the specified timezone.</returns>
    /// <remarks>
    /// This method calculates the end of the current month in the specified timezone by first determining the start of the next month and then subtracting one tick. It is particularly useful for tasks that require alignment with the end of the month in specific time zones.
    /// </remarks>
    [Pure]
    public static System.DateTime ToEndOfTzMonth(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzMonth(utcNow, tzInfo, 1).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified UTC DateTime to the very last moment of the previous month according to a specific timezone, and then converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The target timezone information.</param>
    /// <returns>A new DateTime instance in UTC, representing the last moment of the previous month in the specified timezone.</returns>
    /// <remarks>
    /// This method calculates the end of the previous month in the specified timezone by determining the start of the current month and then subtracting one tick. Useful for aligning tasks with the end of the month in various time zones, especially for retrospective data processing.
    /// </remarks>
    [Pure]
    public static System.DateTime ToEndOfPreviousTzMonth(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzMonth(utcNow, tzInfo, 0).AddTicks(-1);
    }

    /// <summary>
    /// Converts the specified UTC date and time to the start of the previous month according to the specified time zone.
    /// </summary>
    /// <remarks>
    /// This method calculates the start of the current month for the given UTC date and time in the specified time zone, then moves back to the first moment of the previous month.
    /// It is marked with the [Pure] attribute, indicating that the method does not modify any object state and that its return value depends solely on its input parameters.
    /// </remarks>
    /// <param name="utcNow">The UTC date and time to convert.</param>
    /// <param name="tzInfo">The time zone to consider for the conversion.</param>
    /// <returns>A <see cref="System.DateTime"/> object representing the first moment of the previous month in the specified time zone.</returns>
    [Pure]
    public static System.DateTime ToStartOfPreviousTzMonth(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzMonth(utcNow, tzInfo, -1);
    }

    /// <summary>
    /// Converts the specified UTC DateTime to a specific timezone, then adjusts it to the start of the next month in that timezone, and converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The target timezone information.</param>
    /// <returns>A new DateTime instance in UTC, representing the start of the next month in the specified timezone.</returns>
    /// <remarks>
    /// This method is designed to handle time zone conversions explicitly. It is particularly useful for scheduling tasks based on the local time of a specific timezone.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfNextTzMonth(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzMonth(utcNow, tzInfo, 1);
    }

    /// <summary>
    /// Converts the specified UTC date and time to the end of the next month according to the specified time zone.
    /// </summary>
    /// <remarks>
    /// This method first calculates the end of the current month for the given UTC date and time in the specified time zone, then advances to the last moment of the next month. 
    /// It is marked with the [Pure] attribute, indicating that the method does not modify any object state and that its return value depends only on its input parameters.
    /// </remarks>
    /// <param name="utcNow">The UTC date and time to convert.</param>
    /// <param name="tzInfo">The time zone to consider for the conversion.</param>
    /// <returns>A <see cref="System.DateTime"/> object representing the last moment of the next month in the specified time zone.</returns>
    [Pure]
    public static System.DateTime ToEndOfNextTzMonth(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzMonth(utcNow, tzInfo, 2).AddTicks(-1);
    }

    private static System.DateTime GetStartOfTzMonth(System.DateTime utc, System.TimeZoneInfo timeZoneInfo, int monthOffset)
    {
        System.DateTime utcInstant = utc.Kind == System.DateTimeKind.Utc
            ? utc
            : System.DateTime.SpecifyKind(utc, System.DateTimeKind.Utc);
        if (ReferenceEquals(timeZoneInfo, System.TimeZoneInfo.Utc))
        {
            return monthOffset == 0 ? utcInstant.ToStartOfMonth() : ShiftMonthStart(utcInstant, monthOffset);
        }

        System.DateTime local = System.TimeZoneInfo.ConvertTimeFromUtc(utcInstant, timeZoneInfo);
        System.DateTime start = monthOffset == 0 ? local.ToStartOfMonth() : ShiftMonthStart(local, monthOffset);
        System.DateTime boundary = System.DateTime.SpecifyKind(start, System.DateTimeKind.Unspecified);

        ref var cache = ref _lastBoundary;
        bool sameZone = ReferenceEquals(cache.Zone, timeZoneInfo);
        if (sameZone)
        {
            if (cache.Local == boundary)
                return cache.Utc;
            if (cache.PreviousLocal == boundary)
                return cache.PreviousUtc;
        }

        System.DateTime resolved = ResolveUncached(boundary, timeZoneInfo);
        cache = sameZone
            ? (timeZoneInfo, boundary, resolved, cache.Local, cache.Utc)
            : (timeZoneInfo, boundary, resolved, boundary, resolved);
        return resolved;
    }

    // Keep both ends of a range on this thread. Changing zones replaces both entries.
    [System.ThreadStatic]
    private static (System.TimeZoneInfo? Zone, System.DateTime Local, System.DateTime Utc, System.DateTime PreviousLocal, System.DateTime PreviousUtc) _lastBoundary;

    private static System.DateTime ResolveUncached(System.DateTime boundary, System.TimeZoneInfo timeZoneInfo)
    {
        while (timeZoneInfo.IsInvalidTime(boundary))
            boundary = boundary.AddMinutes(1);

        if (timeZoneInfo.IsAmbiguousTime(boundary))
        {
            System.TimeSpan[] offsets = timeZoneInfo.GetAmbiguousTimeOffsets(boundary);
            System.TimeSpan chosenOffset = offsets[0] >= offsets[1] ? offsets[0] : offsets[1];
            return System.DateTime.SpecifyKind(boundary - chosenOffset, System.DateTimeKind.Utc);
        }

        return System.TimeZoneInfo.ConvertTimeToUtc(boundary, timeZoneInfo);
    }


    private static System.DateTime ShiftMonthStart(System.DateTime dateTime, int monthOffset)
    {
        (int year, int month, _) = dateTime;

        // Preserve the original validation order near the representable limits.
        if (year is 1 or 9999)
            return dateTime.ToStartOfMonth().AddMonths(monthOffset);

        int target = month + monthOffset;
        if (target > 12)
        {
            target -= 12;
            year++;
        }
        else if (target < 1)
        {
            target += 12;
            year--;
        }

        return new System.DateTime(year, target, 1, 0, 0, 0, dateTime.Kind);
    }
}
