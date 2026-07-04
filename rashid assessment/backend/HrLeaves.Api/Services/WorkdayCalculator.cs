namespace HrLeaves.Api.Services;

public static class WorkdayCalculator
{
    // counts days between start and end inclusive, skipping Saturdays and Sundays
    public static decimal CountWeekdays(DateTime start, DateTime end)
    {
        var days = 0;
        for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
        {
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                days++;
        }

        return days;
    }
}
