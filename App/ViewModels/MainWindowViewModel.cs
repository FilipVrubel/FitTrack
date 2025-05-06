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

    [ObservableProperty]
    private bool isLoggedIn;

    public MainWindowViewModel()
    {
        ShowLogin();
    }

    public void ShowLogin()
    {
        IsLoggedIn = false;
        CurrentViewModel = new LoginViewModel(this);
    }

    public void ShowSignUp()
    {
        IsLoggedIn = false;
        CurrentViewModel = new SignUpViewModel(this);
    }

    public void ShowHomePage()
    {
        IsLoggedIn = true;
        CurrentViewModel = new HomePageViewModel(this);
    }

    public void ShowGym()
    {
        CurrentViewModel = new GymCreateViewModel(this);
    }

    [RelayCommand]
    private void Logout()
    {
        ShowLogin();
    }
}
