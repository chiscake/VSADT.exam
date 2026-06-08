using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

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
    /// Создаёт и показывает модальный диалог с обновляемым временем.
    /// </summary>
    private void ShowCurrentTimeDialog()
    {
        var dialog = new Window
        {
            Title = "Текущее время",
            Width = 360,
            Height = 160,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            Owner = this
        };

        var timeText = new TextBlock
        {
            FontSize = 18,
            TextAlignment = TextAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        void UpdateTime() =>
            timeText.Text = DateTime.Now.ToString("HH:mm:ss — dd MMMM yyyy", CultureInfo.CurrentCulture);

        UpdateTime();

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        timer.Tick += (_, _) => UpdateTime();
        timer.Start();

        dialog.Closed += (_, _) => timer.Stop();

        var okButton = new Button
        {
            Content = "OK",
            Width = 80,
            Height = 28,
            IsDefault = true,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        okButton.Click += (_, _) => dialog.Close();

        var layout = new StackPanel
        {
            Margin = new Thickness(20),
            VerticalAlignment = VerticalAlignment.Center
        };
        layout.Children.Add(timeText);
        layout.Children.Add(new Border { Height = 16 });
        layout.Children.Add(okButton);

        dialog.Content = layout;
        dialog.ShowDialog();
    }
}
