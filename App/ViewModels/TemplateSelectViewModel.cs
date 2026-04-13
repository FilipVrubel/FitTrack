using System;
using System.Collections.ObjectModel;
using System.Linq;
using App.Models;
using App.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class TemplateSelectViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    public ObservableCollection<Template> Templates { get; } = new();

    [ObservableProperty]
    private Template? selectedTemplate;

    public TemplateSelectViewModel(User user, MainWindowViewModel main)
    {
        _main = main;

        var factory = new FitTrackContextFactory();
        using var context = factory.CreateDbContext([]);
        
        var templates = context.Templates
            .Where(t => t.UserId == user.Id)
            .Include(t => t.Exercises)
            .ToList();
        
        foreach (var t in templates)
            Templates.Add(t);
    }

    [RelayCommand]
    private void Confirm()
    {
        if (SelectedTemplate != null)
            _main.LoadTemplateIntoGymCreate(SelectedTemplate);
    }
}