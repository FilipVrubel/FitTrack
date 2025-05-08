using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using App.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App.ViewModels;

public partial class GymCreateViewModel : ViewModelBase
{
    [ObservableProperty] private string _exerciseName;
    [ObservableProperty] private string _sets;
    [ObservableProperty] private string _reps;
    [ObservableProperty] private string _weight;
    [ObservableProperty] private DateTime _currentDate = DateTime.Today;

    private readonly User _loggedUser;

    public ObservableCollection<GymSet> Exercises { get; set; } = new();

    private readonly MainWindowViewModel _main;
    
    public GymCreateViewModel(MainWindowViewModel main, User loggedUser)
    {
        _main = main;
        _loggedUser = loggedUser;
    }

    [RelayCommand]
    public void ConfirmExercise()
    {
        Exercises.Add(new GymSet
        {
            ExerciseName = ExerciseName,
            Reps = Int32.Parse(Reps),
            Sets = Int32.Parse(Sets),
            Weight = Int32.Parse(Weight)
        });
    }

    [RelayCommand]
    public async Task SaveWorkoutAsync()
    {
        var factory = new FitTrackContextFactory();
        using var db = factory.CreateDbContext(Array.Empty<string>());
        
        var workout = new Workout
        {
            Type = "gym",
            Date = DateTime.Today,
            UserId = _loggedUser.Id,
            Exercises = Exercises.ToList() // attach sets to workout
        };

        db.Workouts.Add(workout);
        await db.SaveChangesAsync();
    }
    
    
    
    [RelayCommand]
    public void AddExercise()
    {
        
    }
}

