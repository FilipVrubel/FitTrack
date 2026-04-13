using System;
using System.Linq;
using App.Models;

namespace App.ExtensionMethods;

public static class WorkoutExtensions
{
    public static IQueryable<Workout> ApplyTimePeriodFilter(this IQueryable<Workout> query, string timePeriod)
    {
        DateTime currentDate = DateTime.Now;

        switch (timePeriod)
        {
            case "Week":
                return query.Where(w => w.Date >= currentDate.AddDays(-7));
            case "Month":
                return query.Where(w => w.Date >= currentDate.AddMonths(-1));
            case "Year":
                return query.Where(w => w.Date >= currentDate.AddYears(-1));
            case "All Time":
                return query;
            default:
                return query;
        }
    }
}