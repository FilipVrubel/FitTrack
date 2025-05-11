using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using App.Models;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App.ViewModels;

public partial class TemplateCreateViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _templateName;
    
    [ObservableProperty]
    private string? _validationMessage;
    
    public ObservableCollection<TemplateExerciseViewModel> Exercises { get; } = new();
    private User _user;
    
    public TemplateCreateViewModel(User user)
    {
        _user = user;
        AddExercise();
    }
    
    [RelayCommand]
    private void AddExercise()
    {
        Exercises.Add(new TemplateExerciseViewModel());
    }
    
    [RelayCommand]
    private async Task SaveTemplateAsync()
    {
        if (string.IsNullOrWhiteSpace(TemplateName) || 
            Exercises.Any(e => string.IsNullOrWhiteSpace(e.ExerciseName)))
        {
            ValidationMessage = "Please fill in all fields";
            return;
        }
        
        var template = new Template
        {
            Name = TemplateName,
            UserId = _user.Id,
            Exercises = Exercises.Select(e => new TemplateExercise
            {
                Name = e.ExerciseName,
            }).ToList()
        };
        
        var factory = new FitTrackContextFactory();
        await using var context = factory.CreateDbContext([]);
        
        context.Templates.Add(template);
        await context.SaveChangesAsync();

        ResetState();
    }

    private void ResetState()
    {
        Exercises.Clear();
        Exercises.Add(new TemplateExerciseViewModel());
        TemplateName = string.Empty;
        ValidationMessage = string.Empty;
    }
    
}