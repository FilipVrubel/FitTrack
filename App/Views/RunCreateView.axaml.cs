using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace App.Views;

public partial class RunCreateView : UserControl
{
    public RunCreateView()
    {
        InitializeComponent();
    }
    
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}