using System.Windows;

namespace Task08.MonthsTable;

public partial class MainWindow : Window
{
    private readonly MonthsTable _monthsTable = new();

    /// <summary>
    /// Инициализирует окно и показывает диалог месяцев при загрузке.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => ShowMonthsDialog();
    }

    /// <summary>
    /// Открывает диалог с таблицей месяцев по нажатию кнопки.
    /// </summary>
    private void ShowMonthsButton_Click(object sender, RoutedEventArgs e)
    {
        ShowMonthsDialog();
    }

    /// <summary>
    /// Показывает модальный диалог с таблицей месяцев.
    /// </summary>
    private void ShowMonthsDialog()
    {
        var dialog = new MonthsDialog(_monthsTable) { Owner = this };
        dialog.ShowDialog();
    }
}
