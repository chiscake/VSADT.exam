namespace Task05.NodePolygon;

public sealed class PolygonNode
{
    public int Id { get; init; }
    public double X { get; init; }
    public double Y { get; init; }

    public override string ToString() => $"{Id}: ({X}; {Y})";
}
