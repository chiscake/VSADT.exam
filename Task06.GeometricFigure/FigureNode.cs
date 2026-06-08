namespace Task06.GeometricFigure;

public sealed class FigureNode
{
    public int Id { get; init; }
    public double X { get; init; }
    public double Y { get; init; }

    public override string ToString() => $"{Id}: ({X}; {Y})";
}
