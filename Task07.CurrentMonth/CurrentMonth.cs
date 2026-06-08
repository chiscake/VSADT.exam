using System.Globalization;
using System.IO;

namespace Task07.CurrentMonth;

/// <summary>
/// Класс для вывода названия текущего месяца.
/// </summary>
public class CurrentMonth
{
    /// <summary>
    /// Возвращает название текущего месяца.
    /// </summary>
    public string GetName() => GetName(DateTime.Now);

    /// <summary>
    /// Возвращает название месяца для указанной даты.
    /// </summary>
    public string GetName(DateTime date) =>
        date.ToString("MMMM", CultureInfo.CurrentCulture);

    /// <summary>
    /// Записывает название текущего месяца в поток вывода.
    /// </summary>
    public void WriteTo(TextWriter writer) => writer.WriteLine(GetName());
}
