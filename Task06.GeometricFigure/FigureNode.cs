namespace Task06.GeometricFigure;

/// <summary>
/// Узел геометрической фигуры с номером и координатами.
/// </summary>
public sealed class FigureNode
{
    /// <summary>
    /// Номер узла.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Координата X узла.
    /// </summary>
    public double X { get; init; }

    /// <summary>
    /// Координата Y узла.
    /// </summary>
    public double Y { get; init; }

    /// <summary>
    /// Возвращает строковое представление узла для списка.
    /// </summary>
    public override string ToString() => $"{Id}: ({Math.Round(X)}; {Math.Round(Y)})";
}
