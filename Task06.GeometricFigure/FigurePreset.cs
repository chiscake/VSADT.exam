namespace Task06.GeometricFigure;

/// <summary>
/// Готовый набор узлов и порядок их соединения для фигуры.
/// </summary>
public sealed class FigurePreset
{
    /// <summary>
    /// Название фигуры.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Узлы фигуры.
    /// </summary>
    public required IReadOnlyList<FigureNode> Nodes { get; init; }

    /// <summary>
    /// Порядок соединения узлов (номера через пробел).
    /// </summary>
    public required string ConnectionOrder { get; init; }

    /// <summary>
    /// Список всех доступных пресетов фигур.
    /// </summary>
    public static IReadOnlyList<FigurePreset> All { get; } =
    [
        new FigurePreset
        {
            Name = "Треугольник",
            Nodes =
            [
                new() { Id = 1, X = 50, Y = 85 },
                new() { Id = 2, X = 15, Y = 20 },
                new() { Id = 3, X = 85, Y = 20 }
            ],
            ConnectionOrder = "1 2 3 1"
        },
        new FigurePreset
        {
            Name = "Прямоугольник",
            Nodes =
            [
                new() { Id = 1, X = 15, Y = 20 },
                new() { Id = 2, X = 85, Y = 20 },
                new() { Id = 3, X = 85, Y = 60 },
                new() { Id = 4, X = 15, Y = 60 }
            ],
            ConnectionOrder = "1 2 3 4 1"
        },
        new FigurePreset
        {
            Name = "Квадрат",
            Nodes =
            [
                new() { Id = 1, X = 25, Y = 25 },
                new() { Id = 2, X = 75, Y = 25 },
                new() { Id = 3, X = 75, Y = 75 },
                new() { Id = 4, X = 25, Y = 75 }
            ],
            ConnectionOrder = "1 2 3 4 1"
        },
        new FigurePreset
        {
            Name = "Ромб",
            Nodes =
            [
                new() { Id = 1, X = 50, Y = 90 },
                new() { Id = 2, X = 90, Y = 50 },
                new() { Id = 3, X = 50, Y = 10 },
                new() { Id = 4, X = 10, Y = 50 }
            ],
            ConnectionOrder = "1 2 3 4 1"
        },
        new FigurePreset
        {
            Name = "Трапеция",
            Nodes =
            [
                new() { Id = 1, X = 20, Y = 20 },
                new() { Id = 2, X = 80, Y = 20 },
                new() { Id = 3, X = 65, Y = 70 },
                new() { Id = 4, X = 35, Y = 70 }
            ],
            ConnectionOrder = "1 2 3 4 1"
        },
        new FigurePreset
        {
            Name = "Пятиугольник",
            Nodes = CreateRegularPolygon(5, 50, 50, 40),
            ConnectionOrder = "1 2 3 4 5 1"
        },
        new FigurePreset
        {
            Name = "Шестиугольник",
            Nodes = CreateRegularPolygon(6, 50, 50, 40),
            ConnectionOrder = "1 2 3 4 5 6 1"
        }
    ];

    /// <summary>
    /// Создаёт узлы правильного многоугольника по центру и радиусу.
    /// </summary>
    private static IReadOnlyList<FigureNode> CreateRegularPolygon(int sides, double centerX, double centerY, double radius)
    {
        var nodes = new List<FigureNode>(sides);
        double startAngle = -Math.PI / 2;

        for (int i = 0; i < sides; i++)
        {
            double angle = startAngle + 2 * Math.PI * i / sides;
            nodes.Add(new FigureNode
            {
                Id = i + 1,
                X = Math.Round(centerX + radius * Math.Cos(angle), 1),
                Y = Math.Round(centerY + radius * Math.Sin(angle), 1)
            });
        }

        return nodes;
    }
}
