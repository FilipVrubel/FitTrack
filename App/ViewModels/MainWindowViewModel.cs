using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";
    
    [ObservableProperty]
    private ObservableObject currentViewModel;

    public MainWindowViewModel()
    {
        CurrentViewModel = new LoginViewModel(this);
    }
    
    public void ShowSignUp() => CurrentViewModel = new SignUpViewModel(this);
    public void ShowLogin() => CurrentViewModel = new LoginViewModel(this);
}
