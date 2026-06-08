using System.Globalization;

namespace Task08.MonthsTable;

/// <summary>
/// Перечень месяцев года с выделением текущего.
/// </summary>
public class MonthsTable
{
    /// <summary>
    /// Возвращает перечень месяцев с выделением текущего.
    /// </summary>
    public IReadOnlyList<MonthInfo> GetAll() => GetAll(DateTime.Now);

    /// <summary>
    /// Возвращает перечень месяцев для указанной даты.
    /// </summary>
    public IReadOnlyList<MonthInfo> GetAll(DateTime date)
    {
        int currentMonth = date.Month;
        var culture = CultureInfo.CurrentCulture;

        return Enumerable.Range(1, 12)
            .Select(month => new MonthInfo
            {
                Number = month,
                Name = culture.DateTimeFormat.GetMonthName(month),
                IsCurrent = month == currentMonth
            })
            .ToList();
    }
}

/// <summary>
/// Сведения об одном месяце в таблице.
/// </summary>
public class MonthInfo
{
    /// <summary>
    /// Порядковый номер месяца (1–12).
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    /// Название месяца.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Признак текущего месяца.
    /// </summary>
    public bool IsCurrent { get; init; }
}
