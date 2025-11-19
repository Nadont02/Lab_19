using Avalonia.Controls;

namespace Lab_19_Clicker.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is ViewModels.MainViewModel vm) {
            vm.Counter++;
        }
    }
}
