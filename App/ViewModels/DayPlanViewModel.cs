using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace App.ViewModels;

public partial class DayPlanViewModel : ViewModelBase
{
    public string DayOfWeek { get; }

    [ObservableProperty] public IWorkoutOption? selectedOption;
    public ObservableCollection<IWorkoutOption> AvailableOptions { get; set; }
    public DayPlanViewModel(string dayOfWeek)
    {
        DayOfWeek = dayOfWeek;
    }
    
    
    public string DayDisplay => DayOfWeek[0].ToString();
}
