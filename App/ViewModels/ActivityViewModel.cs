using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using App.Models;

using App.ViewModels.Workout;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public class ActivityViewModel : ViewModelBase
{
    public ObservableCollection<WorkoutBase> Workouts { get; } = new();

    private readonly User _loggedUser;

    public ActivityViewModel(User loggedUser)
    {
        _loggedUser = loggedUser;
        InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);

        var gymWorkouts = await db.Workouts
            .Where(w => w.UserId == _loggedUser.Id && w.Type.ToLower() == "gym" && w.Exercises != null)
            .Include(w => w.Exercises)
            .Select(w => new GymWorkoutViewModel
            {
                Date = w.Date,
                Type = "Gym",
                Exercises = w.Exercises!.ToList()
            })
            .ToListAsync();

        var runWorkouts = await db.Workouts
            .Where(w => w.UserId == _loggedUser.Id && w.Type.ToLower() == "run" && w.Run != null)
            .Include(w => w.Run)
            .Select(w => new RunWorkoutViewModel
            {
                Date = w.Date,
                Type = "Run",
                DistanceKm = w.Run!.DistanceKm,
                Duration = w.Run.Duration,
                Pace = w.Run.Pace,
            })
            .ToListAsync();

        var merged = gymWorkouts
            .Cast<WorkoutBase>()
            .Concat(runWorkouts)
            .OrderByDescending(w => w.Date);

        foreach (var workout in merged)
            Workouts.Add(workout);
    }
}