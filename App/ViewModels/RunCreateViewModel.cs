using System;
using System.Globalization;
using System.Threading.Tasks;
using App.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App.ViewModels;

public partial class RunCreateViewModel : ViewModelBase
{
    [ObservableProperty] private string duration;
    [ObservableProperty] private string distanceKm;
    [ObservableProperty] private string pace;
    [ObservableProperty] private DateTime currentDate = DateTime.Today;
    

    private readonly User _loggedUser;
    private readonly MainWindowViewModel _main;
    
    public RunCreateViewModel(MainWindowViewModel main, User loggedUser)
    {
        _main = main;
        _loggedUser = loggedUser;
    }
    
    public Run CreateRun() => new()
    {
        DistanceKm = decimal.Parse(DistanceKm),
        Duration = TimeSpan.Parse(Duration),
        Pace = TimeSpan.ParseExact(Pace, "mm\\:ss", CultureInfo.InvariantCulture)
    };

    [RelayCommand]
    public async Task SaveRunAsync()
    {
        var factory = new FitTrackContextFactory();
        using var db = factory.CreateDbContext(Array.Empty<string>());

        var workout = new Models.Workout
        {
            Type = "Run",
            Date = DateTime.Now,
            UserId = _loggedUser.Id,
            Run = CreateRun()
        };

        db.Workouts.Add(workout);
        await db.SaveChangesAsync();
        
        _main.ShowHomePage();
    }
}