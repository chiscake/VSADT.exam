using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Task05.NodePolygon;

public partial class MainWindow : Window
{
    private readonly Dictionary<int, PolygonNode> _nodes = new();
    private IReadOnlyList<int> _connectionOrder = [];
    private bool _figureDrawn;

    private static readonly PolygonNode[] PresetNodes =
    [
        new() { Id = 1, X = 10, Y = 10 },
        new() { Id = 2, X = 60, Y = 10 },
        new() { Id = 3, X = 60, Y = 40 },
        new() { Id = 4, X = 10, Y = 40 }
    ];

    private const string PresetConnectionOrder = "1 3 2 4 1";

    /// <summary>
    /// Инициализирует главное окно приложения.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Добавляет узел с введёнными координатами в список.
    /// </summary>
    private void AddNodeButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(NodeIdTextBox.Text.Trim(), out int id))
        {
            ShowError("Введите корректный номер узла.");
            return;
        }

        if (!TryParseDouble(NodeXTextBox.Text, out double x))
        {
            ShowError("Введите корректное значение X.");
            return;
        }

        if (!TryParseDouble(NodeYTextBox.Text, out double y))
        {
            ShowError("Введите корректное значение Y.");
            return;
        }

        _nodes[id] = new PolygonNode { Id = id, X = x, Y = y };
        RefreshNodesList();
        HideError();

        NodeIdTextBox.Text = (id + 1).ToString(CultureInfo.CurrentCulture);
        NodeXTextBox.Clear();
        NodeYTextBox.Clear();
        NodeXTextBox.Focus();
    }

    /// <summary>
    /// Загружает узлы и порядок обхода из задания.
    /// </summary>
    private void LoadPresetButton_Click(object sender, RoutedEventArgs e)
    {
        _nodes.Clear();
        foreach (var node in PresetNodes)
        {
            _nodes[node.Id] = node;
        }

        ConnectionOrderTextBox.Text = PresetConnectionOrder;
        RefreshNodesList();
        HideError();
        DrawFigure();
    }

    /// <summary>
    /// Строит фигуру по текущим узлам и порядку соединения.
    /// </summary>
    private void DrawButton_Click(object sender, RoutedEventArgs e)
    {
        DrawFigure();
    }

    /// <summary>
    /// Очищает область рисования, не удаляя узлы.
    /// </summary>
    private void ClearCanvasButton_Click(object sender, RoutedEventArgs e)
    {
        FigureCanvas.Children.Clear();
        _figureDrawn = false;
        HideError();
    }

    /// <summary>
    /// Удаляет все узлы и очищает область рисования.
    /// </summary>
    private void ClearNodesButton_Click(object sender, RoutedEventArgs e)
    {
        _nodes.Clear();
        _connectionOrder = [];
        _figureDrawn = false;
        RefreshNodesList();
        FigureCanvas.Children.Clear();
        HideError();
    }

    /// <summary>
    /// Перерисовывает фигуру при изменении размера холста.
    /// </summary>
    private void FigureCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_figureDrawn)
        {
            DrawFigure();
        }
    }

    /// <summary>
    /// Обновляет список узлов в интерфейсе.
    /// </summary>
    private void RefreshNodesList()
    {
        NodesListBox.ItemsSource = null;
        NodesListBox.ItemsSource = _nodes.Values.OrderBy(n => n.Id).ToList();
    }

    /// <summary>
    /// Проверяет данные и запускает отрисовку фигуры.
    /// </summary>
    private void DrawFigure()
    {
        if (!TryParseConnectionOrder(ConnectionOrderTextBox.Text, out var connectionOrder, out string? error))
        {
            ShowError(error ?? "Некорректный порядок соединения узлов.");
            return;
        }

        if (_nodes.Count == 0)
        {
            ShowError("Добавьте хотя бы один узел.");
            return;
        }

        foreach (int nodeId in connectionOrder)
        {
            if (!_nodes.ContainsKey(nodeId))
            {
                ShowError($"Узел {nodeId} отсутствует в списке.");
                return;
            }
        }

        HideError();
        _connectionOrder = connectionOrder;
        _figureDrawn = true;
        RenderFigure();
    }

    /// <summary>
    /// Рисует многоугольник, узлы и подписи на холсте.
    /// </summary>
    private void RenderFigure()
    {
        FigureCanvas.Children.Clear();

        double width = FigureCanvas.ActualWidth;
        double height = FigureCanvas.ActualHeight;
        // Холст ещё не размечен — откладываем отрисовку.
        if (width < 10 || height < 10)
        {
            return;
        }

        const double margin = 30;
        double plotWidth = width - 2 * margin;
        double plotHeight = height - 2 * margin;

        // Узлы в порядке обхода и границы по всем координатам.
        var nodes = _connectionOrder.Select(id => _nodes[id]).ToList();
        double xMin = _nodes.Values.Min(n => n.X);
        double xMax = _nodes.Values.Max(n => n.X);
        double yMin = _nodes.Values.Min(n => n.Y);
        double yMax = _nodes.Values.Max(n => n.Y);

        // Запас по краям, чтобы узлы не касались рамки.
        double xPadding = Math.Max((xMax - xMin) * 0.15, 5);
        double yPadding = Math.Max((yMax - yMin) * 0.15, 5);
        xMin -= xPadding;
        xMax += xPadding;
        yMin -= yPadding;
        yMax += yPadding;

        // Все узлы на одной линии — задаём минимальный видимый диапазон.
        if (Math.Abs(xMax - xMin) < double.Epsilon)
        {
            xMin -= 1;
            xMax += 1;
        }

        if (Math.Abs(yMax - yMin) < double.Epsilon)
        {
            yMin -= 1;
            yMax += 1;
        }

        // Перевод координат узлов в пиксели (ось y направлена вниз).
        double ToCanvasX(double x) => margin + (x - xMin) / (xMax - xMin) * plotWidth;
        double ToCanvasY(double y) => margin + plotHeight - (y - yMin) / (yMax - yMin) * plotHeight;

        // Рамка области построения.
        var border = new Rectangle
        {
            Width = plotWidth,
            Height = plotHeight,
            Stroke = Brushes.LightGray,
            StrokeThickness = 1,
            Fill = Brushes.Transparent
        };
        Canvas.SetLeft(border, margin);
        Canvas.SetTop(border, margin);
        FigureCanvas.Children.Add(border);

        // Рёбра между соседними узлами в порядке обхода.
        for (int i = 0; i < _connectionOrder.Count - 1; i++)
        {
            var from = nodes[i];
            var to = nodes[i + 1];
            FigureCanvas.Children.Add(new Line
            {
                X1 = ToCanvasX(from.X),
                Y1 = ToCanvasY(from.Y),
                X2 = ToCanvasX(to.X),
                Y2 = ToCanvasY(to.Y),
                Stroke = Brushes.DodgerBlue,
                StrokeThickness = 2
            });
        }

        // Все узлы: точка и подпись с номером.
        foreach (var node in _nodes.Values)
        {
            const double radius = 6;
            double canvasX = ToCanvasX(node.X);
            double canvasY = ToCanvasY(node.Y);

            var ellipse = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Fill = Brushes.OrangeRed,
                Stroke = Brushes.DarkRed,
                StrokeThickness = 1
            };
            Canvas.SetLeft(ellipse, canvasX - radius);
            Canvas.SetTop(ellipse, canvasY - radius);
            FigureCanvas.Children.Add(ellipse);

            var label = new TextBlock
            {
                Text = node.Id.ToString(CultureInfo.CurrentCulture),
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black
            };
            Canvas.SetLeft(label, canvasX + radius + 2);
            Canvas.SetTop(label, canvasY - 8);
            FigureCanvas.Children.Add(label);
        }

        // Подпись порядка обхода над областью рисования.
        var title = new TextBlock
        {
            Text = $"Обход: {string.Join(" ", _connectionOrder)}",
            FontWeight = FontWeights.SemiBold
        };
        Canvas.SetLeft(title, margin);
        Canvas.SetTop(title, 4);
        FigureCanvas.Children.Add(title);
    }

    /// <summary>
    /// Разбирает строку с порядком соединения узлов.
    /// </summary>
    /// <param name="text">Строка с номерами узлов через пробел.</param>
    /// <param name="order">Разобранный порядок соединения узлов.</param>
    /// <param name="error">Сообщение об ошибке при неудачном разборе.</param>
    private static bool TryParseConnectionOrder(string? text, out List<int> order, out string? error)
    {
        order = [];
        error = null;

        if (string.IsNullOrWhiteSpace(text))
        {
            error = "Укажите порядок соединения узлов.";
            return false;
        }

        var parts = text.Trim()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        if (parts.Count < 2)
        {
            error = "Укажите минимум два узла в порядке обхода.";
            return false;
        }

        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int id))
            {
                error = $"Некорректный номер узла: «{part}».";
                return false;
            }

            order.Add(id);
        }

        return true;
    }

    /// <summary>
    /// Пытается разобрать строку как число с плавающей точкой.
    /// </summary>
    private static bool TryParseDouble(string? text, out double value)
    {
        return double.TryParse(
            text?.Trim(),
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out value);
    }

    /// <summary>
    /// Показывает сообщение об ошибке в интерфейсе.
    /// </summary>
    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }

    /// <summary>
    /// Скрывает сообщение об ошибке.
    /// </summary>
    private void HideError()
    {
        ErrorTextBlock.Visibility = Visibility.Collapsed;
    }
}
