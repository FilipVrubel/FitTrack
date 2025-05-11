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
    [ObservableProperty]
    private DateTime currentDate = DateTime.Today;

    private readonly User _loggedUser;
    private readonly MainWindowViewModel _main;
    
    public ObservableCollection<ExerciseFormViewModel> ExerciseForms { get; } = new();

    public GymCreateViewModel(MainWindowViewModel main, User loggedUser, Template? template = null)
    {
        _main = main;
        _loggedUser = loggedUser;
        
        if (template != null)
        {
            foreach (var ex in template.Exercises)
            {
                ExerciseForms.Add(new ExerciseFormViewModel()
                {
                    ExerciseName = ex.Name
                });
            }
        }
        else
        {
            AddExercise();
        }
    }
    
    [RelayCommand]
    private void LoadTemplate()
    {
        _main.ShowTemplateSelect();
    }

    [RelayCommand]
    public void AddExercise()
    {
        ExerciseForms.Add(new ExerciseFormViewModel());
    }

    [RelayCommand]
    public async Task SaveWorkoutAsync()
    {
        var validExercises = ExerciseForms
            .Where(e => e.IsValid)
            .Select(e => e.ToGymSet())
            .ToList();

        if (!validExercises.Any())
            return; // Optionally show an error to user

        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);

        var workout = new Models.Workout
        {
            Type = "Gym",
            Date = DateTime.Now,
            UserId = _loggedUser.Id,
            Exercises = validExercises
        };

        db.Workouts.Add(workout);
        await db.SaveChangesAsync();
        
        _main.ShowHomePage();
    }
}


