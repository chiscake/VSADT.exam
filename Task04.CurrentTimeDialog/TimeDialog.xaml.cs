using System.Globalization;
using System.Windows;
using System.Windows.Threading;

namespace Task04.CurrentTimeDialog;

public partial class TimeDialog : Window
{
    private readonly DispatcherTimer _timer;

    /// <summary>
    /// Создаёт диалог с обновляемым текущим временем.
    /// </summary>
    public TimeDialog()
    {
        InitializeComponent();
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += (_, _) => UpdateTime();
    }

    /// <summary>
    /// Показывает время и запускает таймер обновления.
    /// </summary>
    private void TimeDialog_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateTime();
        _timer.Start();
    }

    /// <summary>
    /// Останавливает таймер при закрытии диалога.
    /// </summary>
    private void TimeDialog_Closed(object? sender, EventArgs e) => _timer.Stop();

    /// <summary>
    /// Обновляет текст текущим временем и датой.
    /// </summary>
    private void UpdateTime() =>
        TimeText.Text = DateTime.Now.ToString("HH:mm:ss — dd MMMM yyyy", CultureInfo.CurrentCulture);

    /// <summary>
    /// Закрывает диалог по нажатию OK.
    /// </summary>
    private void OkButton_Click(object sender, RoutedEventArgs e) => Close();
}
