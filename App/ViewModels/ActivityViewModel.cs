using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using App.Models;
using App.ViewModels.Workout;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class ActivityViewModel : ViewModelBase
{
    public ObservableCollection<WorkoutBase> Workouts { get; } = new();
    public ObservableCollection<string> WorkoutTypes { get; } = new ObservableCollection<string> { "All", "Gym", "Run" };
    public ObservableCollection<string> TimePeriods { get; } = new ObservableCollection<string> { "All Time", "Week", "Month", "Year" };

    private readonly User _loggedUser;

    [ObservableProperty]
    private string selectedWorkoutType;

    [ObservableProperty]
    private string selectedTimePeriod;

    public ActivityViewModel(User loggedUser)
    {
        _loggedUser = loggedUser;
        SelectedWorkoutType = "All";  // Default value
        SelectedTimePeriod = "All Time";  // Default value
        InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await LoadFilteredWorkouts();
    }

    [RelayCommand]
    public async Task LoadFilteredWorkouts()
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);

        // Start with base query for gym and run workouts
        var gymWorkoutsQuery = db.Workouts
            .Where(w => w.UserId == _loggedUser.Id && w.Type.ToLower() == "gym" && w.Exercises != null)
            .Include(w => w.Exercises)
            .Select(w => new GymWorkoutViewModel
            {
                Date = w.Date,
                Type = "Gym",
                Exercises = w.Exercises!.ToList()
            });

        var runWorkoutsQuery = db.Workouts
            .Where(w => w.UserId == _loggedUser.Id && w.Type.ToLower() == "run" && w.Run != null)
            .Include(w => w.Run)
            .Select(w => new RunWorkoutViewModel
            {
                Date = w.Date,
                Type = "Run",
                DistanceKm = w.Run!.DistanceKm,
                Duration = w.Run.Duration,
                Pace = w.Run.Pace,
            });

        // Filter by time period
        var startDate = GetStartDateForTimePeriod(SelectedTimePeriod);

        if (startDate.HasValue)
        {
            gymWorkoutsQuery = gymWorkoutsQuery.Where(w => w.Date >= startDate.Value);
            runWorkoutsQuery = runWorkoutsQuery.Where(w => w.Date >= startDate.Value);
        }

        // Combine gym and run workouts
        var gymWorkouts = await gymWorkoutsQuery.ToListAsync();
        var runWorkouts = await runWorkoutsQuery.ToListAsync();

        var merged = gymWorkouts
            .Cast<WorkoutBase>()
            .Concat(runWorkouts)
            .Where(w => w.Type == SelectedWorkoutType || SelectedWorkoutType == "All")
            .OrderByDescending(w => w.Date);

        Workouts.Clear();
        foreach (var workout in merged)
        {
            Workouts.Add(workout);
        }
    }

    private DateTime? GetStartDateForTimePeriod(string timePeriod)
    {
        var currentDate = DateTime.Now;

        return timePeriod switch
        {
            "Week" => currentDate.AddDays(-7),
            "Month" => currentDate.AddMonths(-1),
            "Year" => currentDate.AddYears(-1),
            "All Time" => null,
            _ => null
        };
    }
}
