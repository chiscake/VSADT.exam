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

    private const double PlotMargin = 30;
    private const double CanvasWidth = 560;
    private const double CanvasHeight = 520;
    private const double PlotWidth = CanvasWidth - 2 * PlotMargin;
    private const double PlotHeight = CanvasHeight - 2 * PlotMargin;
    private const double WorldMin = 0;
    private const double WorldMax = 100;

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

        AddNode(id, x, y);
    }

    /// <summary>
    /// Добавляет узел по клику на холсте.
    /// </summary>
    private void FigureCanvas_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        var position = e.GetPosition(FigureCanvas);

        if (position.X < PlotMargin || position.X > PlotMargin + PlotWidth
            || position.Y < PlotMargin || position.Y > PlotMargin + PlotHeight)
        {
            return;
        }

        var (x, y) = CanvasToWorld(position.X, position.Y);
        int id = _nodes.Count == 0 ? 1 : _nodes.Keys.Max() + 1;
        AddNode(id, x, y, fromCanvas: true);
    }

    /// <summary>
    /// Добавляет узел с указанными координатами и обновляет интерфейс.
    /// </summary>
    private void AddNode(int id, double x, double y, bool fromCanvas = false)
    {
        if (fromCanvas)
        {
            x = Math.Round(x);
            y = Math.Round(y);
        }

        _nodes[id] = new PolygonNode { Id = id, X = x, Y = y };
        RefreshNodesList();
        HideError();

        NodeIdTextBox.Text = (id + 1).ToString(CultureInfo.CurrentCulture);
        NodeXTextBox.Text = Math.Round(x).ToString(CultureInfo.CurrentCulture);
        NodeYTextBox.Text = Math.Round(y).ToString(CultureInfo.CurrentCulture);

        if (fromCanvas)
        {
            ApplySequentialConnectionOrder();
            if (_nodes.Count >= 2)
            {
                DrawFigure();
            }
            else
            {
                RenderNodesPreview();
            }
        }
        else
        {
            UpdateCanvasDisplay();
        }
    }

    /// <summary>
    /// Задаёт порядок соединения узлов по возрастанию номера с замыканием контура.
    /// </summary>
    private void ApplySequentialConnectionOrder()
    {
        var ids = _nodes.Keys.OrderBy(nodeId => nodeId).ToList();
        if (ids.Count == 0)
        {
            ConnectionOrderTextBox.Text = string.Empty;
            return;
        }

        ConnectionOrderTextBox.Text = ids.Count >= 2
            ? string.Join(" ", ids.Concat([ids[0]]))
            : ids[0].ToString(CultureInfo.CurrentCulture);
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
    /// Обновляет холст: фигуру или предпросмотр узлов.
    /// </summary>
    private void UpdateCanvasDisplay()
    {
        if (_figureDrawn && TryParseConnectionOrder(ConnectionOrderTextBox.Text, out _, out _))
        {
            DrawFigure();
            return;
        }

        RenderNodesPreview();
    }

    /// <summary>
    /// Рисует узлы на холсте без рёбер.
    /// </summary>
    private void RenderNodesPreview()
    {
        FigureCanvas.Children.Clear();

        if (_nodes.Count == 0)
        {
            return;
        }

        DrawPlotFrame();
        DrawNodes();
    }

    /// <summary>
    /// Переводит координаты холста в координаты узла.
    /// </summary>
    private static (double X, double Y) CanvasToWorld(double canvasX, double canvasY)
    {
        double x = WorldMin + (canvasX - PlotMargin) / PlotWidth * (WorldMax - WorldMin);
        double y = WorldMin + (PlotMargin + PlotHeight - canvasY) / PlotHeight * (WorldMax - WorldMin);
        return (x, y);
    }

    /// <summary>
    /// Переводит координаты узла в координаты холста.
    /// </summary>
    private static (double X, double Y) WorldToCanvas(double x, double y)
    {
        double canvasX = PlotMargin + (x - WorldMin) / (WorldMax - WorldMin) * PlotWidth;
        double canvasY = PlotMargin + PlotHeight - (y - WorldMin) / (WorldMax - WorldMin) * PlotHeight;
        return (canvasX, canvasY);
    }

    /// <summary>
    /// Рисует рамку области построения.
    /// </summary>
    private void DrawPlotFrame()
    {
        var border = new Rectangle
        {
            Width = PlotWidth,
            Height = PlotHeight,
            Stroke = Brushes.LightGray,
            StrokeThickness = 1,
            Fill = Brushes.Transparent
        };
        Canvas.SetLeft(border, PlotMargin);
        Canvas.SetTop(border, PlotMargin);
        FigureCanvas.Children.Add(border);
    }

    /// <summary>
    /// Рисует все узлы и подписи на холсте.
    /// </summary>
    private void DrawNodes()
    {
        foreach (var node in _nodes.Values)
        {
            const double radius = 6;
            var (canvasX, canvasY) = WorldToCanvas(node.X, node.Y);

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
    }

    /// <summary>
    /// Рисует многоугольник, узлы и подписи на холсте.
    /// </summary>
    private void RenderFigure()
    {
        FigureCanvas.Children.Clear();

        // Узлы в порядке обхода.
        var nodes = _connectionOrder.Select(id => _nodes[id]).ToList();

        double ToCanvasX(double x) => WorldToCanvas(x, 0).X;
        double ToCanvasY(double y) => WorldToCanvas(0, y).Y;

        DrawPlotFrame();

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

        DrawNodes();

        // Подпись порядка обхода над областью рисования.
        var title = new TextBlock
        {
            Text = $"Обход: {string.Join(" ", _connectionOrder)}",
            FontWeight = FontWeights.SemiBold
        };
        Canvas.SetLeft(title, PlotMargin);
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
