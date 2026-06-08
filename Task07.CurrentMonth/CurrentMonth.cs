using System.Globalization;
using System.IO;

namespace Task07.CurrentMonth;

/// <summary>
/// Класс для вывода названия текущего месяца.
/// </summary>
public class CurrentMonth
{
    public string GetName() => GetName(DateTime.Now);

    public string GetName(DateTime date) =>
        date.ToString("MMMM", CultureInfo.CurrentCulture);

    public void WriteTo(TextWriter writer) => writer.WriteLine(GetName());
}
