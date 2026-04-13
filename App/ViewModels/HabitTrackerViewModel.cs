using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using App.Models;

namespace App.ViewModels;

public partial class HabitTrackerViewModel : ViewModelBase
{
    private readonly User _user;

    [ObservableProperty]
    private DateTime currentMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    [ObservableProperty]
    private ObservableCollection<HabitDay> days = new();

    [ObservableProperty]
    private string selectedWorkout;

    public HabitTrackerViewModel(User user)
    {
        _user = user;
        
    }

    [RelayCommand]
    private async Task PrevMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(-1);
        await LoadDays();
    }

    [RelayCommand]
    private void NextMonth()
    {
        if (CurrentMonth < new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1))
        {
            CurrentMonth = CurrentMonth.AddMonths(1);
        }
    }

    [RelayCommand]
    private async Task MarkAsDoneAsync()
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);
        
        var today = DateTime.Today;
        var todayDay = Days.FirstOrDefault(d => d.Date.Date == today);
        if (todayDay is null || todayDay.IsDone)
            return;

        todayDay.IsDone = true;
        todayDay.UpdateFill();

        db.CompletedWorkouts.Add(new CompletedWorkout { Date = today, UserId = _user.Id, IsDone = true});
        await db.SaveChangesAsync();
    }


    public async Task LoadDays()
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);
        
        Days.Clear();

        var today = DateTime.Today;
        var startDate = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
        var totalDays = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);
        var allDates = Enumerable.Range(0, totalDays)
            .Select(d => startDate.AddDays(d))
            .ToList();

        var weekStarts = allDates.Select(d => GetStartOfWeek(d)).Distinct().ToList();

        var plannedWorkouts = await db.PlannedWorkouts
            .Include(p => p.Template) // 👈 include related Template
            .Where(p => p.UserId == _user.Id && weekStarts.Contains(p.WeekStartDate))
            .ToListAsync();

        var completed= await db.CompletedWorkouts
            .Where(w => w.UserId == _user.Id &&
                        w.Date.Month == CurrentMonth.Month &&
                        w.Date.Year == CurrentMonth.Year)
            .Select(w => w.Date.Date)
            .ToHashSetAsync();

        HabitDay todayHabit = null;

        foreach (var date in allDates)
        {
            var plan = plannedWorkouts.FirstOrDefault(p =>
                p.WeekStartDate == GetStartOfWeek(date) &&
                p.DayOfWeek == date.DayOfWeek);

            string planName = plan?.Type switch
            {
                WorkoutType.Run => "Run",
                WorkoutType.Rest => "Rest",
                WorkoutType.Template => plan.Template?.Name ?? "Template",
                _ => ""
            };

            var habitDay = new HabitDay(date)
            {
                Plan = planName,
                IsDone = completed.Contains(date)
            };

            habitDay.UpdateFill();
            Days.Add(habitDay);

            if (date.Date == today.Date)
            {
                todayHabit = habitDay;
            }
        }

        SelectedWorkout = todayHabit?.Plan ?? "No workout planned";
    }




    private static DateTime GetStartOfWeek(DateTime date, DayOfWeek startDay = DayOfWeek.Monday)
    {
        int diff = (7 + (date.DayOfWeek - startDay)) % 7;
        return date.AddDays(-diff).Date;
    }
}
