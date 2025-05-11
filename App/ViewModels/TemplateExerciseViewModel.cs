using CommunityToolkit.Mvvm.ComponentModel;

namespace App.ViewModels;

public partial class TemplateExerciseViewModel : ViewModelBase
{
    [ObservableProperty] private string _exerciseName;
    
}