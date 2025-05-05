namespace App.ViewModels;

public partial class GymCreateViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    
    public GymCreateViewModel(MainWindowViewModel main)
    {
        _main = main;
    }
}

