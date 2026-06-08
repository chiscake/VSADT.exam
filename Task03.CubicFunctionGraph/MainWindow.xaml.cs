using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Task03.CubicFunctionGraph;

public partial class MainWindow : Window
{
    private readonly CubicFunction _function = new();
    private double _graphXMin = -2;
    private double _graphXMax = 2;
    private bool _loaded = false;

    /// <summary>
    /// Инициализирует окно графика и выполняет первичный расчёт.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        Title = $"График функции — {CubicFunction.Equation}";
        Loaded += (_, _) =>
        {
            _loaded = true;
            UpdateCalculation();
            UpdateGraphRange();
        };
    }

    /// <summary>
    /// Пересчитывает y при изменении введённого значения x.
    /// </summary>
    private void XInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateCalculation();
    }

    /// <summary>
    /// Обновляет диапазон x и перерисовывает график.
    /// </summary>
    private void GraphRangeTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateGraphRange();
    }

    /// <summary>
    /// Проверяет ввод x и отображает вычисленное значение y.
    /// </summary>
    private void UpdateCalculation()
    {
        if (!_loaded) return;

        if (!TryParseDouble(XInputTextBox.Text, out double x))
        {
            ShowValidationError("Введите корректное числовое значение x.");
            ResultTextBlock.Text = string.Empty;
            return;
        }

        HideValidationError();
        double y = _function.Calculate(x);
        ResultTextBlock.Text = $"y = {y.ToString("G6", CultureInfo.CurrentCulture)}";
    }

    /// <summary>
    /// Проверяет границы диапазона x и запускает отрисовку графика.
    /// </summary>
    private void UpdateGraphRange()
    {
        if (!_loaded) return;

        if (!TryParseDouble(XMinTextBox.Text, out double xMin))
        {
            ShowGraphError("Некорректное значение «x от».");
            return;
        }

        if (!TryParseDouble(XMaxTextBox.Text, out double xMax))
        {
            ShowGraphError("Некорректное значение «x до».");
            return;
        }

        if (Math.Abs(xMax - xMin) < double.Epsilon)
        {
            ShowGraphError("Диапазон x должен быть ненулевым.");
            return;
        }

        HideGraphError();
        _graphXMin = xMin;
        _graphXMax = xMax;
        DrawGraph();
    }

    /// <summary>
    /// Перерисовывает график при изменении размера области.
    /// </summary>
    private void GraphCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DrawGraph();
    }

    /// <summary>
    /// Строит график функции на холсте для текущего диапазона x.
    /// </summary>
    private void DrawGraph()
    {
        GraphCanvas.Children.Clear();

        double width = GraphCanvas.ActualWidth;
        double height = GraphCanvas.ActualHeight;
        // Холст ещё не размечен — откладываем отрисовку до следующего вызова.
        if (width < 10 || height < 10)
        {
            return;
        }

        // Отступы под подписи осей и заголовок.
        const double marginLeft = 52;
        const double marginRight = 16;
        const double marginTop = 30;
        const double marginBottom = 40;
        double plotWidth = width - marginLeft - marginRight;
        double plotHeight = height - marginTop - marginBottom;

        // Точки графика и автоматический диапазон по оси y.
        var points = _function.GetPoints(_graphXMin, _graphXMax, 400);
        double yMin = points.Min(p => p.Y);
        double yMax = points.Max(p => p.Y);

        // Небольшой запас сверху и снизу, чтобы линия не прилипала к рамке.
        double yPadding = Math.Max((yMax - yMin) * 0.1, 0.5);
        yMin -= yPadding;
        yMax += yPadding;

        // Константная функция: задаём минимальный видимый диапазон по y.
        if (Math.Abs(yMax - yMin) < double.Epsilon)
        {
            yMin -= 1;
            yMax += 1;
        }

        // Перевод математических координат в пиксели холста (ось y направлена вниз).
        double ToCanvasX(double x) => marginLeft + (x - _graphXMin) / (_graphXMax - _graphXMin) * plotWidth;
        double ToCanvasY(double y) => marginTop + plotHeight - (y - yMin) / (yMax - yMin) * plotHeight;

        DrawAxes(marginLeft, marginTop, plotWidth, plotHeight, yMin, yMax, ToCanvasX, ToCanvasY);

        // Ломаная линия по вычисленным точкам.
        var polyline = new Polyline
        {
            Stroke = Brushes.DodgerBlue,
            StrokeThickness = 2,
            Fill = Brushes.Transparent
        };

        foreach (var (x, y) in points)
        {
            polyline.Points.Add(new Point(ToCanvasX(x), ToCanvasY(y)));
        }

        GraphCanvas.Children.Add(polyline);

        // Подпись уравнения над областью графика.
        var title = new TextBlock
        {
            Text = CubicFunction.Equation,
            FontWeight = FontWeights.SemiBold
        };
        Canvas.SetLeft(title, marginLeft);
        Canvas.SetTop(title, 4);
        GraphCanvas.Children.Add(title);
    }

    /// <summary>
    /// Рисует оси координат, рамку области и подписи делений.
    /// </summary>
    /// <param name="marginLeft">Отступ области графика слева.</param>
    /// <param name="marginTop">Отступ области графика сверху.</param>
    /// <param name="plotWidth">Ширина области построения графика.</param>
    /// <param name="plotHeight">Высота области построения графика.</param>
    /// <param name="yMin">Минимальное значение y на оси.</param>
    /// <param name="yMax">Максимальное значение y на оси.</param>
    /// <param name="toCanvasX">Преобразование координаты x в координату холста.</param>
    /// <param name="toCanvasY">Преобразование координаты y в координату холста.</param>
    private void DrawAxes(
        double marginLeft,
        double marginTop,
        double plotWidth,
        double plotHeight,
        double yMin,
        double yMax,
        Func<double, double> toCanvasX,
        Func<double, double> toCanvasY)
    {
        const double tickLength = 6;
        var axisBrush = Brushes.Black;
        double plotBottom = marginTop + plotHeight;
        double plotRight = marginLeft + plotWidth;

        // Рамка области построения.
        var border = new Rectangle
        {
            Width = plotWidth,
            Height = plotHeight,
            Stroke = Brushes.LightGray,
            StrokeThickness = 1,
            Fill = Brushes.Transparent
        };
        Canvas.SetLeft(border, marginLeft);
        Canvas.SetTop(border, marginTop);
        GraphCanvas.Children.Add(border);

        // Ось Oy — только если ноль попадает в диапазон x.
        if (_graphXMin <= 0 && _graphXMax >= 0)
        {
            double x0 = toCanvasX(0);
            GraphCanvas.Children.Add(new Line
            {
                X1 = x0,
                Y1 = marginTop,
                X2 = x0,
                Y2 = plotBottom,
                Stroke = axisBrush,
                StrokeThickness = 1
            });
        }

        // Ось Ox — только если ноль попадает в диапазон y.
        if (yMin <= 0 && yMax >= 0)
        {
            double y0 = toCanvasY(0);
            GraphCanvas.Children.Add(new Line
            {
                X1 = marginLeft,
                Y1 = y0,
                X2 = plotRight,
                Y2 = y0,
                Stroke = axisBrush,
                StrokeThickness = 1
            });
        }

        // Деления и подписи по оси x (внизу области).
        foreach (double x in GetTicks(_graphXMin, _graphXMax))
        {
            double canvasX = toCanvasX(x);
            // Пропускаем деления за пределами видимой области.
            if (canvasX < marginLeft - 1 || canvasX > plotRight + 1)
            {
                continue;
            }

            GraphCanvas.Children.Add(new Line
            {
                X1 = canvasX,
                Y1 = plotBottom,
                X2 = canvasX,
                Y2 = plotBottom + tickLength,
                Stroke = axisBrush,
                StrokeThickness = 1
            });

            var label = CreateAxisLabel(FormatTickValue(x));
            label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(label, canvasX - label.DesiredSize.Width / 2);
            Canvas.SetTop(label, plotBottom + tickLength + 2);
            GraphCanvas.Children.Add(label);
        }

        // Деления и подписи по оси y (слева от области).
        foreach (double y in GetTicks(yMin, yMax))
        {
            double canvasY = toCanvasY(y);
            if (canvasY < marginTop - 1 || canvasY > plotBottom + 1)
            {
                continue;
            }

            GraphCanvas.Children.Add(new Line
            {
                X1 = marginLeft - tickLength,
                Y1 = canvasY,
                X2 = marginLeft,
                Y2 = canvasY,
                Stroke = axisBrush,
                StrokeThickness = 1
            });

            var label = CreateAxisLabel(FormatTickValue(y));
            label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(label, marginLeft - tickLength - label.DesiredSize.Width - 4);
            Canvas.SetTop(label, canvasY - label.DesiredSize.Height / 2);
            GraphCanvas.Children.Add(label);
        }
    }

    /// <summary>
    /// Создаёт текстовую подпись для деления оси.
    /// </summary>
    private static TextBlock CreateAxisLabel(string text) => new()
    {
        Text = text,
        FontSize = 11,
        Foreground = Brushes.Black
    };

    /// <summary>
    /// Форматирует числовое значение деления для отображения на оси.
    /// </summary>
    private static string FormatTickValue(double value)
    {
        if (Math.Abs(value) < 1e-10)
        {
            return "0";
        }

        return value.ToString("G4", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Возвращает «удобные» значения делений для заданного интервала.
    /// </summary>
    /// <param name="min">Нижняя граница интервала.</param>
    /// <param name="max">Верхняя граница интервала.</param>
    /// <param name="targetTickCount">Желаемое количество делений на оси.</param>
    private static IReadOnlyList<double> GetTicks(double min, double max, int targetTickCount = 8)
    {
        double range = max - min;
        if (range <= 0)
        {
            return [];
        }

        // Грубый шаг и его порядок величины (1, 10, 100, …).
        double roughStep = range / targetTickCount;
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(roughStep)));
        double normalized = roughStep / magnitude;

        // Округление до «удобных» значений: 1, 2, 5 или 10.
        double niceStep = normalized switch
        {
            <= 1.5 => 1,
            <= 3 => 2,
            <= 7 => 5,
            _ => 10
        } * magnitude;

        // Первое деление — ближайшее сверху к min, кратное niceStep.
        double start = Math.Ceiling(min / niceStep) * niceStep;
        var ticks = new List<double>();
        // Небольшой допуск, чтобы включить последнее деление при погрешности double.
        for (double value = start; value <= max + niceStep * 0.001; value += niceStep)
        {
            ticks.Add(value);
        }

        return ticks;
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
    /// Показывает сообщение об ошибке ввода значения x.
    /// </summary>
    private void ShowValidationError(string message)
    {
        ValidationErrorTextBlock.Text = message;
        ValidationErrorTextBlock.Visibility = Visibility.Visible;
        XInputTextBox.BorderBrush = Brushes.Red;
    }

    /// <summary>
    /// Скрывает сообщение об ошибке ввода значения x.
    /// </summary>
    private void HideValidationError()
    {
        ValidationErrorTextBlock.Visibility = Visibility.Collapsed;
        XInputTextBox.ClearValue(Control.BorderBrushProperty);
    }

    /// <summary>
    /// Показывает сообщение об ошибке диапазона графика.
    /// </summary>
    private void ShowGraphError(string message)
    {
        GraphErrorTextBlock.Text = message;
        GraphErrorTextBlock.Visibility = Visibility.Visible;
    }

    /// <summary>
    /// Скрывает сообщение об ошибке диапазона графика.
    /// </summary>
    private void HideGraphError()
    {
        GraphErrorTextBlock.Visibility = Visibility.Collapsed;
    }
}
