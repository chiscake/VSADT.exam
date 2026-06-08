using System.Windows;

namespace Task07.CurrentMonth;

public partial class MainWindow : Window
{
    private readonly CurrentMonth _currentMonth = new();

    /// <summary>
    /// Инициализирует окно и показывает текущий месяц при загрузке.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => ShowCurrentMonth();
    }

    /// <summary>
    /// Обновляет отображаемый месяц по нажатию кнопки.
    /// </summary>
    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        ShowCurrentMonth();
    }

    /// <summary>
    /// Выводит название текущего месяца в интерфейсе.
    /// </summary>
    private void ShowCurrentMonth()
    {
        MonthNameTextBlock.Text = _currentMonth.GetName();
    }
}
