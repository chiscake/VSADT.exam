namespace Task03.CubicFunctionGraph;

/// <summary>
/// Функция y = x - x² + x³.
/// </summary>
public class CubicFunction
{
    public double Calculate(double x) => x - (x * x) + (x * x * x);

    public IReadOnlyList<(double X, double Y)> GetPoints(double xMin, double xMax, int pointCount)
    {
        if (pointCount < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(pointCount), "Количество точек должно быть не меньше 2.");
        }

        if (xMin > xMax)
        {
            (xMin, xMax) = (xMax, xMin);
        }

        var points = new List<(double X, double Y)>(pointCount);
        double step = (xMax - xMin) / (pointCount - 1);

        for (int i = 0; i < pointCount; i++)
        {
            double x = xMin + step * i;
            points.Add((x, Calculate(x)));
        }

        return points;
    }

    public static string Equation => "y = x - x² + x³";
}
