using App.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace App.ViewModels;

public partial class ExerciseFormViewModel : ObservableObject
{
    [ObservableProperty] private string exerciseName;
    [ObservableProperty] private string sets;
    [ObservableProperty] private string reps;
    [ObservableProperty] private string weight;

    public bool IsValid =>
        !string.IsNullOrWhiteSpace(ExerciseName) &&
        int.TryParse(Sets, out var s) && s > 0 &&
        int.TryParse(Reps, out var r) && r > 0 &&
        decimal.TryParse(Weight, out var w) && w > 0;

    public GymSet ToGymSet() => new()
    {
        ExerciseName = ExerciseName,
        Sets = int.Parse(Sets),
        Reps = int.Parse(Reps),
        Weight = decimal.Parse(Weight)
    };
}
