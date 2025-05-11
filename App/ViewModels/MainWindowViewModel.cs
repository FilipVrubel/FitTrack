using App.Models;
using App.Views;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
    public void ShowActivity()
    {
        CurrentViewModel = new ActivityViewModel(LoggedUser); ;
    }

    [RelayCommand]
    public void ShowProgress()
    {
        CurrentViewModel = new ProgressViewModel(LoggedUser!);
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
