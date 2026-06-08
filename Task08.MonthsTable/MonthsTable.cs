using System.Globalization;

namespace Task08.MonthsTable;

/// <summary>
/// Перечень месяцев года с выделением текущего.
/// </summary>
public class MonthsTable
{
    public IReadOnlyList<MonthInfo> GetAll() => GetAll(DateTime.Now);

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

public class MonthInfo
{
    public int Number { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsCurrent { get; init; }
}
