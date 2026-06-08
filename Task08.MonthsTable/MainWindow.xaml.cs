using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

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
    /// Создаёт и показывает модальный диалог с таблицей месяцев.
    /// </summary>
    private void ShowMonthsDialog()
    {
        // Модальное окно по центру главного окна.
        var dialog = new Window
        {
            Title = "Перечень месяцев",
            Width = 360,
            Height = 420,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            Owner = this
        };

        // Таблица месяцев только для просмотра.
        var dataGrid = new DataGrid
        {
            ItemsSource = _monthsTable.GetAll(),
            IsReadOnly = true,
            AutoGenerateColumns = false,
            HeadersVisibility = DataGridHeadersVisibility.Column,
            CanUserAddRows = false,
            CanUserDeleteRows = false,
            CanUserResizeRows = false,
            SelectionMode = DataGridSelectionMode.Single,
            GridLinesVisibility = DataGridGridLinesVisibility.All,
            Margin = new Thickness(16, 16, 16, 0)
        };

        // Колонки: номер и название месяца.
        dataGrid.Columns.Add(new DataGridTextColumn
        {
            Header = "№",
            Binding = new Binding(nameof(MonthInfo.Number)),
            Width = 50
        });
        dataGrid.Columns.Add(new DataGridTextColumn
        {
            Header = "Месяц",
            Binding = new Binding(nameof(MonthInfo.Name)),
            Width = new DataGridLength(1, DataGridLengthUnitType.Star)
        });

        // Подсветка строки текущего месяца.
        var rowStyle = new Style(typeof(DataGridRow));
        var currentMonthTrigger = new DataTrigger
        {
            Binding = new Binding(nameof(MonthInfo.IsCurrent)),
            Value = true
        };
        currentMonthTrigger.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(255, 235, 156))));
        currentMonthTrigger.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.SemiBold));
        rowStyle.Triggers.Add(currentMonthTrigger);
        dataGrid.RowStyle = rowStyle;

        // Кнопка закрытия диалога.
        var okButton = new Button
        {
            Content = "OK",
            Width = 80,
            Height = 28,
            IsDefault = true,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 12, 0, 16)
        };
        okButton.Click += (_, _) => dialog.Close();

        // Таблица занимает всё пространство, кнопка — внизу.
        var layout = new Grid();
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        Grid.SetRow(dataGrid, 0);
        Grid.SetRow(okButton, 1);
        layout.Children.Add(dataGrid);
        layout.Children.Add(okButton);

        dialog.Content = layout;
        dialog.ShowDialog(); // Блокирует главное окно до закрытия.
    }
}
