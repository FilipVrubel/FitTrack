using Avalonia.Controls;
using App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
