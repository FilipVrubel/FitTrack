using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace App.Views;

public partial class GymCreateView : UserControl
{
    public GymCreateView()
    {
        InitializeComponent();
    }
    
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}