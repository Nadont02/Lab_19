using System.Diagnostics;
using Avalonia.Controls;

namespace Lab_19.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //Debug.WriteLine($"Click! Celsius={Celsius.Text}");
        if (double.TryParse(Celsius.Text, out double C))
        {
            var F = C * 9 / 5 + 32;
            Fahrenheit.Text = F.ToString("0.0");
        }
        else
        {
            Celsius.Text = "0";
            Fahrenheit.Text = "0";
        }
    }
}
