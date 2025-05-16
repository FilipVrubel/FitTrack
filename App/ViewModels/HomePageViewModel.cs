using CommunityToolkit.Mvvm.Input;

namespace App.ViewModels;

public partial class HomePageViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    public HomePageViewModel(MainWindowViewModel main)
    {
        _main = main;
    }
    
    [RelayCommand]
    private void GoToGym() => _main.ShowGym();
    
    [RelayCommand]
    private void GoToRun() => _main.ShowRun();
}