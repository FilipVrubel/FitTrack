using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Models;
using App.Views;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableObject currentViewModel;

    public User? LoggedUser { get; set; }

    [ObservableProperty] private bool isLoggedIn;

    public MainWindowViewModel()
    {
        IsLoggedIn = false;
        ShowLogin();
    }

    public void ShowLogin()
    {
        IsLoggedIn = false;
        LoggedUser = null;
        CurrentViewModel = new LoginViewModel(this);
    }

    public void ShowSignUp()
    {
        LoggedUser = null;
        IsLoggedIn = false;
        CurrentViewModel = new SignUpViewModel(this);
    }

    [RelayCommand]
    public void ShowHomePage()
    {
        IsLoggedIn = true;
        CurrentViewModel = new HomePageViewModel(this);

    }

    public void ShowGym()
    {
        CurrentViewModel = new GymCreateViewModel(this, LoggedUser);
    }

    public void ShowRun()
    {
        CurrentViewModel = new RunCreateViewModel(this, LoggedUser);
    }

    [RelayCommand]
    public async Task ShowActivity()
    {
        var vm = new ActivityViewModel(LoggedUser);
        await vm.InitializeAsync();
        CurrentViewModel = vm;
    }

    [RelayCommand]
    public void ShowProgress()
    {
        Console.WriteLine(LoggedUser.Id);
        CurrentViewModel = new ProgressViewModel(LoggedUser!);
    }
    
    [RelayCommand]
    private async Task ShowPlanningAsync()
    {
        var templates = await LoadPlanningViewAsync();
        var planningVm = new PlanningViewModel(templates, LoggedUser!);

        var weekStart = GetStartOfWeek(DateTime.Today);
        await planningVm.LoadPlanAsync(weekStart);

        CurrentViewModel = planningVm;
    }

    private async Task<List<TemplateViewModel>> LoadPlanningViewAsync()
    {
        var factory = new FitTrackContextFactory();
        await using var db = factory.CreateDbContext([]);

        var templates = await db.Templates
            .Where(t => t.UserId == LoggedUser.Id)
            .Select(t => new TemplateViewModel
            {
                Id = t.Id,
                Name = t.Name,
                UserId = t.UserId
            })
            .ToListAsync();

        return templates;
    }

    private static DateTime GetStartOfWeek(DateTime date, DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
    {
        int diff = date.DayOfWeek - firstDayOfWeek;
        if (diff < 0) diff += 7;
        return date.AddDays(-diff).Date;
    }


    [RelayCommand]
    private async Task ShowHabitTracker()
    {
        var vm = new HabitTrackerViewModel(LoggedUser!);
        await vm.LoadDays();
        CurrentViewModel = vm;
    }
    
    [RelayCommand]
    private void ShowTemplateCreate()
    {
        CurrentViewModel = new TemplateCreateViewModel(LoggedUser!);
    }

    public void ShowTemplateSelect()
    {
        CurrentViewModel = new TemplateSelectViewModel(LoggedUser!, this);
    }

    public void LoadTemplateIntoGymCreate(Template selectedTemplate)
    {
        CurrentViewModel = new GymCreateViewModel(this, LoggedUser!, selectedTemplate);
    }
    
    [RelayCommand]
    private void Logout()
    {
        ShowLogin();
    }
}
