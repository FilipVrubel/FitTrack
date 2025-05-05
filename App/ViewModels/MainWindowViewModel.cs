using App.Models;
using App.Views;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ViewModelBase CurrentViewModel { get; private set; }
    public bool IsLoggedIn { get; private set; }

    
    public MainWindowViewModel()
    {
        CurrentViewModel = new LoginViewModel(this);
        IsLoggedIn = false;
    }

    public void OnLoginSuccess()
    {
        IsLoggedIn = true;
        CurrentViewModel = new HomePageViewModel(this);
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(CurrentViewModel));
    }
    
    [RelayCommand]
    public void Logout()
    {
        IsLoggedIn = false;
        CurrentViewModel = new LoginViewModel(this);    
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(CurrentViewModel));
    }
    
    public void ShowSignUp() => CurrentViewModel = new SignUpViewModel(this);
    public void ShowLogin() => CurrentViewModel = new LoginViewModel(this);
    public void ShowHomePage() => CurrentViewModel = new HomePageViewModel(this);

    public void ShowGym()
    {
        CurrentViewModel = new GymCreateViewModel(this);
        OnPropertyChanged(nameof(CurrentViewModel));
    }
        
    

}
