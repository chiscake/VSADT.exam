using System.Windows;

namespace Task07.CurrentMonth;

public partial class MainWindow : Window
{
    private readonly CurrentMonth _currentMonth = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => ShowCurrentMonth();
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        ShowCurrentMonth();
    }

    private void ShowCurrentMonth()
    {
        MonthNameTextBlock.Text = _currentMonth.GetName();
    }
}
