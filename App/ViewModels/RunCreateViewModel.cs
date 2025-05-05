namespace App.ViewModels;

public partial class RunCreateViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    
    public RunCreateViewModel(MainWindowViewModel main)
    {
        _main = main;
    }
}