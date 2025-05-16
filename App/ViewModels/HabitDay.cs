using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
namespace App.ViewModels;

public partial class HabitDay : ObservableObject
{
    public DateTime Date { get; }

    [ObservableProperty]
    private string plan;

    [ObservableProperty]
    private bool isDone;

    [ObservableProperty]
    private IBrush fill;

    public HabitDay(DateTime date)
    {
        Date = date;
        Fill = Brushes.LightGray;
    }

    public void UpdateFill() => Fill = IsDone ? Brushes.LightGreen : Brushes.LightGray;
}
