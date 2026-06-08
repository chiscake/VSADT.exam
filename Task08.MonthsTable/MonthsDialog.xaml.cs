using System.Windows;

namespace Task08.MonthsTable;

public partial class MonthsDialog : Window
{
    /// <summary>
    /// Создаёт диалог с таблицей месяцев.
    /// </summary>
    public MonthsDialog(MonthsTable monthsTable)
    {
        InitializeComponent();
        MonthsGrid.ItemsSource = monthsTable.GetAll();
    }

    /// <summary>
    /// Закрывает диалог по нажатию OK.
    /// </summary>
    private void OkButton_Click(object sender, RoutedEventArgs e) => Close();
}
