
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using App.Models;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class PlanningViewModel : ViewModelBase
{
    public ObservableCollection<DayPlanViewModel> Days { get; } = new()
    {
        new("Monday"), new("Tuesday"),
        new("Wednesday"), new("Thursday"),
        new("Friday"), new("Saturday"),
        new("Sunday")
    };

    public ObservableCollection<IWorkoutOption> AvailableOptions { get; }

    private User _user;
    public PlanningViewModel(List<TemplateViewModel> templates, User user)
    {
         
        _user = user;
        
        AvailableOptions = new ObservableCollection<IWorkoutOption>(
            templates.Cast<IWorkoutOption>()
                .Append(new RunOption())
                .Append(new RestOption()));

        foreach (var day in Days)
        {
            day.AvailableOptions = AvailableOptions;
        }
    }

    public async Task LoadPlanAsync(DateTime weekStart)
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);
        
        var plannedWorkouts = await db.PlannedWorkouts
            .Where(p => p.UserId == _user.Id && p.WeekStartDate == weekStart)
            .ToListAsync();

        foreach (var day in Days)
        {
            var match = plannedWorkouts
                .FirstOrDefault(p => p.DayOfWeek == Enum.Parse<DayOfWeek>(day.DayOfWeek));

            if (match != null)
            {
                day.SelectedOption = match.Type switch
                {
                    WorkoutType.Template =>
                        AvailableOptions.OfType<TemplateViewModel>()
                            .FirstOrDefault(t => t.Id == match.TemplateId),
                    WorkoutType.Run => AvailableOptions.OfType<RunOption>().FirstOrDefault(),
                    WorkoutType.Rest => AvailableOptions.OfType<RestOption>().FirstOrDefault(),
                    _ => null
                };
            }
        }
    }

    [RelayCommand]
    private async Task SavePlanAsync()
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);
        
        var weekStart = GetStartOfWeek(DateTime.Today);

        var planned = Days.Select(d => new PlannedWorkout
        {
            UserId = _user.Id,
            DayOfWeek = Enum.Parse<DayOfWeek>(d.DayOfWeek),
            WeekStartDate = weekStart,
            Type = d.SelectedOption switch
            {
                TemplateViewModel => WorkoutType.Template,
                RunOption => WorkoutType.Run,
                _ => WorkoutType.Rest
            },
            TemplateId = d.SelectedOption is TemplateViewModel t ? t.Id : null
        });

        db.PlannedWorkouts.RemoveRange(
            db.PlannedWorkouts.Where(p => p.WeekStartDate == weekStart));

        await db.PlannedWorkouts.AddRangeAsync(planned);
        await db.SaveChangesAsync();
    }

    private static DateTime GetStartOfWeek(DateTime date, DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
    {
        int diff = date.DayOfWeek - firstDayOfWeek;
        if (diff < 0) diff += 7;
        return date.AddDays(-diff).Date;
    }

}