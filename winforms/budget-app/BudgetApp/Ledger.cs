namespace BudgetApp;

// 계산만 하는 곳 (화면 없음 → 테스트하기 쉬움). 전부 LINQ.
public static class Ledger
{
    public static List<Entry> Month(IEnumerable<Entry> all, int year, int month) =>
        all.Where(e => e.Date.Year == year && e.Date.Month == month)
           .OrderByDescending(e => e.Date)
           .ToList();

    public static (decimal Income, decimal Expense, decimal Balance) Summary(IEnumerable<Entry> entries)
    {
        decimal income = entries.Where(e => e.Kind == EntryKind.Income).Sum(e => e.Amount);
        decimal expense = entries.Where(e => e.Kind == EntryKind.Expense).Sum(e => e.Amount);
        return (income, expense, income - expense);
    }

    public static List<(string Category, decimal Amount)> ByCategory(IEnumerable<Entry> entries) =>
        entries.Where(e => e.Kind == EntryKind.Expense)
               .GroupBy(e => e.Category)
               .Select(g => (g.Key, g.Sum(e => e.Amount)))
               .OrderByDescending(x => x.Item2)
               .ToList();

    // 인덱스 0 = 1일
    public static decimal[] Daily(IEnumerable<Entry> all, int year, int month)
    {
        var days = new decimal[DateTime.DaysInMonth(year, month)];
        foreach (var e in all.Where(e => e.Kind == EntryKind.Expense && e.Date.Year == year && e.Date.Month == month))
            days[e.Date.Day - 1] += e.Amount;
        return days;
    }
}
