using System.Windows;

namespace Task04.CurrentTimeDialog;

public partial class MainWindow : Window
{
    /// <summary>
    /// Инициализирует окно и показывает диалог времени при загрузке.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => ShowCurrentTimeDialog();
    }

    /// <summary>
    /// Открывает диалог с текущим временем по нажатию кнопки.
    /// </summary>
    private void ShowTimeButton_Click(object sender, RoutedEventArgs e)
    {
        ShowCurrentTimeDialog();
    }

    /// <summary>
    /// Показывает модальный диалог с обновляемым временем.
    /// </summary>
    private void ShowCurrentTimeDialog()
    {
        var dialog = new TimeDialog { Owner = this };
        dialog.ShowDialog();
    }
}
